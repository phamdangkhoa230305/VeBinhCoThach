import hashlib
import json
import time
from uuid import uuid4

import httpx
from fastapi.testclient import TestClient

from app.adafruit import AdafruitCloud
from app.main import create_app

TOKEN = {'Authorization': 'Bearer ' + 'c' * 64}
IDENTITY = hashlib.sha256(('c' * 64).encode()).hexdigest()


class FakeIo:
    """Contract tests only: no account credentials or external API calls."""
    def __init__(self):
        self.feeds = {}
        self.posts = []
        self.failure = None

    def __call__(self, request):
        assert request.url.scheme == 'https'
        assert request.url.host == 'io.adafruit.com'
        assert request.headers['X-AIO-Key'] == 'test-key'
        assert 'x-aio-key' not in request.url.query.decode()
        if self.failure:
            return httpx.Response(self.failure, json={'error': 'private server message'})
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


def save(client, levels, revision=0):
    return client.put('/progress', headers=TOKEN, json={
        'requestId': str(uuid4()), 'expectedRevision': revision, 'completedLevels': levels})


def test_private_progress_roundtrip_restores_without_local_database(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app) as client:
        saved = save(client, ['forest', 'ice'])
        assert saved.status_code == 200
        assert client.get('/cloud/status').json()['pending'] == 1
        assert cloud.flush_one()
        assert client.get('/cloud/status').json()['connected']
        assert not cloud.flush_one()  # Publish throttle.
        assert fake.posts[0][1]['profile'] == IDENTITY
        assert 'c' * 64 not in json.dumps(fake.posts)
    second_cloud = AdafruitCloud('test-user', 'test-key', httpx.MockTransport(fake))
    other = create_app(str(tmp_path / 'restored'), str(tmp_path / 'models'), second_cloud, False)
    with TestClient(other) as client:
        restored = client.get('/progress', headers=TOKEN).json()
        assert restored['completedLevels'] == ['forest', 'ice']
        assert restored['unlockedLevels'] == ['forest', 'ice', 'swamp']
        assert client.get('/progress', headers={'Authorization': 'Bearer ' + 'd' * 64}).json()['completedLevels'] == []


def test_outage_and_429_preserve_outbox_and_coalesce_newer_save(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app) as client:
        save(client, ['forest'])
        fake.failure = 429
        assert not cloud.flush_one()
        status = client.get('/cloud/status').json()
        assert status['lastError'] == 'http-429' and status['pending'] == 1
        assert save(client, ['forest', 'ice'], 1).status_code == 200
        assert client.get('/progress', headers=TOKEN).json()['completedLevels'] == ['forest', 'ice']
        fake.failure = None
        assert not cloud.flush_one()  # Still backing off.
        cloud._next_attempt = time.monotonic() - 1
        assert cloud.flush_one()
        assert len(fake.posts) == 1 and fake.posts[0][1]['completedLevels'] == ['forest', 'ice']


def test_progress_survives_backend_restart_while_offline(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app) as client:
        save(client, ['forest'])
    replacement = AdafruitCloud('test-user', 'test-key', httpx.MockTransport(fake))
    with TestClient(create_app(str(tmp_path / 'db'), str(tmp_path / 'models'), replacement, False)):
        assert replacement.status()['pending'] == 1
        assert replacement.flush_one()


def test_public_or_cross_profile_feed_is_rejected_and_remote_cannot_regress(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    feed = cloud.progress_feed(IDENTITY)
    remote = {'schema': 1, 'profile': IDENTITY, 'revision': 10, 'completedLevels': ['forest', 'ice', 'swamp']}
    fake.feeds[feed] = {'key': feed, 'visibility': 'public', 'value': json.dumps(remote)}
    with TestClient(app) as client:
        save(client, ['forest'])
        assert not cloud.flush_one()
        assert cloud.status()['lastError'] == 'feed-must-be-private'
        assert not fake.posts
        fake.feeds[feed]['visibility'] = 'private'
        cloud._next_attempt = 0
        assert cloud.flush_one()
        assert fake.posts[-1][1]['completedLevels'] == remote['completedLevels']
        cloud._next_attempt = 0
        assert client.get('/progress', headers=TOKEN).json()['completedLevels'] == remote['completedLevels']
        fake.feeds[feed]['value'] = json.dumps({**remote, 'profile': 'another-profile'})
        assert client.get('/progress', headers=TOKEN).json()['completedLevels'] == remote['completedLevels']


def test_disabled_cloud_is_explicit_and_does_not_queue(tmp_path):
    with TestClient(create_app(str(tmp_path / 'db'), str(tmp_path / 'models'), AdafruitCloud())) as client:
        assert not client.get('/cloud/status').json()['configured']
        assert save(client, ['forest']).status_code == 200
        assert client.get('/cloud/status').json()['pending'] == 0


def test_recognition_is_coalesced_without_images_or_tokens(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app):
        for label in ['meteor', 'wind', 'barrier']:
            cloud.queue_recognition({'requestId': str(uuid4()), 'label': label, 'confidence': .99,
                                     'accepted': True, 'modelVersion': 'unit-test'})
        assert cloud.status()['pending'] == 1
        assert cloud.flush_one()
        assert fake.posts[-1][1]['label'] == 'barrier'


def test_expired_cloud_value_is_republished_from_durable_progress(tmp_path):
    fake, cloud, app = fixture(tmp_path)
    with TestClient(app) as client:
        assert save(client, ['forest']).status_code == 200
        assert cloud.flush_one()
        fake.feeds[cloud.progress_feed(IDENTITY)]['value'] = None
        cloud._next_attempt = 0
        assert client.get('/progress', headers=TOKEN).json()['completedLevels'] == ['forest']
        assert cloud.status()['pending'] == 1
        assert cloud.flush_one()
        assert fake.posts[-1][1]['completedLevels'] == ['forest']
