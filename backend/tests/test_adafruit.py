import json
import time
from uuid import uuid4

import httpx
from fastapi.testclient import TestClient

from app.adafruit import AdafruitCloud
from app.main import create_app



class FakeIo:
    """Contract tests only: no account credentials or external API calls."""
    def __init__(self):
        self.feeds = {}
        self.posts = []
        self.failure = None
        self.omit_group_feed = None

    def __call__(self, request):
        assert request.url.scheme == 'https'
        assert request.url.host == 'io.adafruit.com'
        assert request.headers['X-AIO-Key'] == 'test-key'
        assert 'x-aio-key' not in request.url.query.decode()
        if self.failure:
            return httpx.Response(self.failure, json={'error': 'private server message'})
        if request.method == 'POST' and request.url.path.endswith('/groups/default/data'):
            records = []
            for item in json.loads(request.content)['feeds']:
                key, value = item['key'], item['value']
                if key == self.omit_group_feed:
                    continue
                assert key in self.feeds and self.feeds[key]['visibility'] == 'private'
                self.feeds[key]['value'] = str(value)
                try:
                    decoded = json.loads(value) if isinstance(value, str) else value
                except ValueError:
                    decoded = value
                self.posts.append((key, decoded))
                records.append({'feed_key': key, 'value': str(value)})
            return httpx.Response(201, json=records)
        path = request.url.path.split('/feeds', 1)[-1].strip('/')
        if request.method == 'POST' and not path:
            feed = json.loads(request.content)['feed']
            assert feed['visibility'] == 'private'
            self.feeds[feed['key']] = {**feed, 'value': None}
            return httpx.Response(201, json=feed)
        key = path.split('/')[0]
        if key not in self.feeds:
            return httpx.Response(404)
        if path.endswith('/data/last'):
            value = self.feeds[key]['value']
            return httpx.Response(404) if value is None else httpx.Response(200, json={'value': value})
        if request.method == 'POST' and path.endswith('/data'):
            value = json.loads(request.content)['value']
            self.feeds[key]['value'] = value
            self.posts.append((key, json.loads(value)))
            return httpx.Response(201, json={'value': value})
        return httpx.Response(200, json=self.feeds[key])


def fixture(tmp_path):
    fake = FakeIo()
    cloud = AdafruitCloud('test-user', 'test-key', httpx.MockTransport(fake))
    app = create_app(str(tmp_path / 'db'), str(tmp_path / 'models'), cloud, cloud_background=False)
    return fake, cloud, app


def test_disabled_cloud_is_explicit_and_does_not_queue(tmp_path):
    with TestClient(create_app(str(tmp_path / 'db'), str(tmp_path / 'models'), AdafruitCloud())) as client:
        assert not client.get('/cloud/status').json()['configured']
        assert client.get('/progress').status_code == 410
        assert client.get('/cloud/status').json()['pending'] == 0


def test_recognition_is_coalesced_without_images_or_tokens(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app):
        for label in ['meteor', 'wind', 'barrier']:
            cloud.queue_recognition({'requestId': str(uuid4()), 'label': label, 'confidence': .99,
                                     'accepted': True, 'modelVersion': 'unit-test'})
        assert cloud.status()['pending'] == 1
        assert cloud.flush_one()
        assert dict(fake.posts)['vbc-recognition']['label'] == 'barrier'


def recognition(label='meteor', confidence=.99889, accepted=True):
    return {'requestId': str(uuid4()), 'label': label, 'confidence': confidence,
            'accepted': accepted, 'modelVersion': 'unit-test'}


def test_monitoring_confidence_and_readable_result_share_source_snapshot(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app):
        source = recognition()
        cloud.queue_recognition(source)
        before = time.monotonic()
        assert cloud.flush_one()
        points = dict(fake.posts)
        assert set(points) == {'vbc-recognition', 'vbc-confidence', 'vbc-confidence-threshold', 'vbc-recognition-display'}
        assert points['vbc-recognition']['requestId'] == source['requestId']
        assert points['vbc-confidence'] == 99.889
        assert points['vbc-confidence-threshold'] == 55
        assert 'Thiên Thạch · Chấp nhận' in points['vbc-recognition-display']
        assert '99,89%' in points['vbc-recognition-display']
        assert 'GMT+7' in points['vbc-recognition-display']
        assert not points['vbc-recognition-display'].startswith('"')
        assert cloud._next_attempt >= before + 20
        assert not cloud.flush_one()
        assert 'c' * 64 not in json.dumps(fake.posts)


def test_monitoring_rejected_result_is_not_reported_as_a_cast(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app):
        cloud.queue_recognition(recognition('wind', .5327, False))
        assert cloud.flush_one()
        points = dict(fake.posts)
        assert points['vbc-confidence'] == 53.27
        assert 'Bão Gió · Từ chối' in points['vbc-recognition-display']
        assert 'đã tung' not in points['vbc-recognition-display'].lower()


def test_monitored_group_outage_retains_latest_queued_recognition(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app):
        cloud.queue_recognition(recognition())
        fake.failure = 429
        assert not cloud.flush_one()
        assert cloud.status()['pending'] == 1
        cloud.queue_recognition(recognition('barrier', .91))
        assert cloud.status()['pending'] == 1
        fake.failure = None
        assert not cloud.flush_one()
        cloud._next_attempt = 0
        assert cloud.flush_one()
        assert dict(fake.posts)['vbc-recognition']['label'] == 'barrier'
        assert dict(fake.posts)['vbc-confidence'] == 91
        assert cloud.status()['pending'] == 0


def test_skipped_group_feed_is_not_acknowledged_as_success(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app):
        cloud.queue_recognition(recognition())
        fake.omit_group_feed = 'vbc-confidence'
        assert not cloud.flush_one()
        assert cloud.status()['lastError'] == 'cloud-group-write-incomplete'
        assert cloud.status()['pending'] == 1
        fake.omit_group_feed = None
        cloud._next_attempt = 0
        assert cloud.flush_one()
        assert cloud.status()['pending'] == 0


def test_display_formats_only_real_valid_values_and_does_not_expose_identity():
    import pytest
    from app.dashboard import recognition_values
    value = {**recognition(), 'at': '2026-12-06T17:01:02+00:00'}
    shown = recognition_values(value)
    assert '07/12/2026 · 00:01:02' in shown['vbc-recognition-display']
    for bad in [float('nan'), float('inf'), -1, 1.1, True]:
        with pytest.raises(ValueError):
            recognition_values({**value, 'confidence': bad})


def test_threshold_line_uses_the_actual_prediction_contract(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app):
        source = {**recognition('wind', .81), 'confidenceThreshold': .73}
        cloud.queue_recognition(source)
        assert cloud.flush_one()
        points = dict(fake.posts)
        assert points['vbc-confidence'] == 81
        assert points['vbc-confidence-threshold'] == 73
        assert points['vbc-recognition']['confidenceThreshold'] == .73


def test_threshold_line_rejects_invalid_threshold_metadata():
    import pytest
    from app.dashboard import recognition_values
    value = {**recognition(), 'at': '2026-12-08T00:00:00+00:00'}
    for threshold in [True, float('nan'), float('inf'), -1, 1.1]:
        with pytest.raises(ValueError):
            recognition_values({**value, 'confidenceThreshold': threshold})
