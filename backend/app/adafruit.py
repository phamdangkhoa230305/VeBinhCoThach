"""Private Adafruit IO snapshots; credentials never leave the backend.

SQLite is the durable local store. A coalescing outbox publishes at most one
data point every five seconds (grouped updates reserve five seconds per point);
a failed request backs off for a minute.
"""
import json
import os
import re
import threading
import time
from datetime import datetime, timezone

import httpx
from .dashboard import recognition_values, campaign_text, CAMPAIGN_TEXT_FEED, DEFAULT_CONFIDENCE_THRESHOLD

LEVELS = ['forest', 'ice', 'swamp', 'fortress']


class CloudError(Exception):
    pass


class AdafruitCloud:
    def __init__(self, username='', key='', transport=None, dashboard_profile=''):
        self.configured = bool(re.fullmatch(r'[a-zA-Z0-9_-]+', username) and key)
        self.username = username
        self.dashboard_profile = dashboard_profile if re.fullmatch(r'[a-f0-9]{64}', dashboard_profile) else ''
        self.client = httpx.Client(
            base_url='https://io.adafruit.com/api/v2/', timeout=5,
            headers={'X-AIO-Key': key}, follow_redirects=False, transport=transport,
        )
        self._lock = threading.RLock()
        self._stop = threading.Event()
        self._thread = None
        self._connect = None
        self._next_attempt = 0.0
        self._last_success = None
        self._last_error = None
        self._feeds = set()

    @classmethod
    def from_env(cls):
        return cls(os.getenv('ADAFRUIT_IO_USERNAME', '').strip(), os.getenv('ADAFRUIT_IO_KEY', '').strip(),
                   dashboard_profile=os.getenv('ADAFRUIT_DASHBOARD_PROFILE', '').strip())

    @staticmethod
    def progress_feed(identity):
        # Full identity is checked in the value too; a prefix collision cannot restore another profile.
        return 'vbc-progress-' + identity[:16]

    def start(self, connect, background=True):
        self._connect = connect
        with connect() as db:
            db.execute('CREATE TABLE IF NOT EXISTS cloud_outbox (feed TEXT PRIMARY KEY, value TEXT NOT NULL, queued_at REAL NOT NULL)')
            if self.configured:
                for row in db.execute('SELECT * FROM progress').fetchall():
                    self.queue_progress(db, row['profile'], row['revision'], json.loads(row['levels']))
        if self.configured and background:
            self._thread = threading.Thread(target=self._run, name='adafruit-outbox', daemon=True)
            self._thread.start()

    def close(self):
        self._stop.set()
        if self._thread:
            self._thread.join(timeout=12)
        self.client.close()

    def _run(self):
        while not self._stop.wait(5):
            try:
                self.flush_one()
            except Exception:
                # Preserve the outbox even if an unexpected local failure occurs.
                self._last_error = 'local-sync-error'

    def queue(self, db, feed, value):
        if not self.configured:
            return
        encoded = json.dumps(value, separators=(',', ':'), ensure_ascii=True)
        if len(encoded.encode()) > 1000:
            raise ValueError('Cloud snapshot exceeds the feed value limit.')
        db.execute('INSERT INTO cloud_outbox VALUES (?,?,?) ON CONFLICT(feed) DO UPDATE SET value=excluded.value',
                   (feed, encoded, time.time()))

    def queue_progress(self, db, identity, revision, levels):
        self.queue(db, self.progress_feed(identity),
                   {'schema': 1, 'profile': identity, 'revision': revision, 'completedLevels': levels})

    def queue_recognition(self, result):
        if not self.configured:
            return
        with self._connect() as db:
            self.queue(db, 'vbc-recognition', {
                'schema': 1, 'requestId': result['requestId'], 'label': result['label'],
                'confidence': round(result['confidence'], 5), 'accepted': result['accepted'],
                'modelVersion': result['modelVersion'],
                'confidenceThreshold': result.get('confidenceThreshold', DEFAULT_CONFIDENCE_THRESHOLD),
                'at': datetime.now(timezone.utc).isoformat(),
            })

    def status(self):
        pending = 0
        if self._connect:
            with self._connect() as db:
                pending = db.execute('SELECT COUNT(*) FROM cloud_outbox').fetchone()[0]
        return {'provider': 'adafruit-io', 'configured': self.configured,
                'connected': bool(self._last_success and not self._last_error),
                'lastSuccess': self._last_success, 'lastError': self._last_error,
                'pending': pending}

    def _request(self, method, path, **kwargs):
        try:
            result = self.client.request(method, path, **kwargs)
        except httpx.HTTPError:
            self._last_error = 'network-error'
            self._next_attempt = time.monotonic() + 60
            raise CloudError(self._last_error) from None
        if result.status_code not in (200, 201, 404):
            self._last_error = 'http-' + str(result.status_code)
            self._next_attempt = time.monotonic() + 60
            raise CloudError(self._last_error)
        return result

    def _ensure_feed(self, feed, create):
        if feed in self._feeds:
            return True
        result = self._request('GET', f'{self.username}/feeds/{feed}')
        if result.status_code == 404:
            if not create:
                return False
            result = self._request('POST', f'{self.username}/feeds', json={
                'feed': {'name': feed, 'key': feed, 'visibility': 'private', 'history': True,
                         'description': 'Ve Binh Co Thach - private game data'}})
        try:
            data = result.json()
            if data.get('visibility') != 'private' or data.get('key') != feed:
                raise ValueError()
        except (ValueError, AttributeError):
            self._last_error = 'feed-must-be-private'
            raise CloudError(self._last_error) from None
        self._feeds.add(feed)
        return True

    def _last(self, feed):
        result = self._request('GET', f'{self.username}/feeds/{feed}/data/last')
        if result.status_code == 404:
            return None
        try:
            return json.loads(result.json()['value'])
        except (ValueError, KeyError, TypeError):
            self._last_error = 'invalid-cloud-data'
            raise CloudError(self._last_error) from None

    def _success(self):
        self._last_success = datetime.now(timezone.utc).isoformat()
        self._last_error = None

    @staticmethod
    def validate_progress(value, identity):
        if (not isinstance(value, dict) or value.get('schema') != 1 or value.get('profile') != identity
                or type(value.get('revision')) is not int or value['revision'] < 0
                or not isinstance(value.get('completedLevels'), list)
                or value['completedLevels'] != LEVELS[:len(value['completedLevels'])]):
            raise CloudError('invalid-cloud-progress')
        return value

    def read_progress(self, identity):
        if not self.configured or time.monotonic() < self._next_attempt:
            return None
        with self._lock:
            feed = self.progress_feed(identity)
            if not self._ensure_feed(feed, create=False):
                self._success()
                return None
            value = self._last(feed)
            if value is not None:
                try:
                    value = self.validate_progress(value, identity)
                except CloudError:
                    self._last_error = 'invalid-cloud-progress'
                    raise
            self._success()
            return value

    def publish_points(self, points, created_at=None):
        """Publish one logical snapshot together; never acknowledge skipped group feeds."""
        for feed in points:
            self._ensure_feed(feed, create=True)
        if len(points) == 1:
            feed, value = next(iter(points.items()))
            payload = {'value': value}
            if created_at:
                payload['created_at'] = created_at
            result = self._request('POST', f'{self.username}/feeds/{feed}/data', json=payload)
            if result.status_code not in (200, 201):
                raise CloudError('cloud-write-failed')
            return
        payload = {'feeds': [{'key': feed, 'value': value} for feed, value in points.items()]}
        if created_at:
            payload['created_at'] = created_at
        result = self._request('POST', f'{self.username}/groups/default/data', json=payload)
        if result.status_code not in (200, 201):
            raise CloudError('cloud-write-failed')
        records = result.json()
        if (not isinstance(records, list)
                or {item.get('feed_key') for item in records if isinstance(item, dict)} != set(points)):
            raise CloudError('cloud-group-write-incomplete')

    def flush_one(self):
        if not self.configured or time.monotonic() < self._next_attempt:
            return False
        with self._lock:
            with self._connect() as db:
                row = db.execute('SELECT * FROM cloud_outbox ORDER BY queued_at LIMIT 1').fetchone()
            if not row:
                return False
            try:
                self._ensure_feed(row['feed'], create=True)
                value = json.loads(row['value'])
                if row['feed'].startswith('vbc-progress-'):
                    remote = self._last(row['feed'])
                    if remote is not None:
                        self.validate_progress(remote, value['profile'])
                        # An offline client must never overwrite a more advanced save.
                        if len(remote['completedLevels']) > len(value['completedLevels']):
                            value = remote
                points = {row['feed']: json.dumps(value, separators=(',', ':'))}
                if self.dashboard_profile:
                    if row['feed'] == 'vbc-recognition':
                        points.update(recognition_values(value))
                    elif (row['feed'].startswith('vbc-progress-')
                          and value.get('profile') == self.dashboard_profile):
                        points[CAMPAIGN_TEXT_FEED] = campaign_text(value)
                self.publish_points(points)
                with self._connect() as db:
                    # A concurrent save may have replaced the queued value during the request.
                    db.execute('DELETE FROM cloud_outbox WHERE feed=? AND value=?', (row['feed'], row['value']))
                self._next_attempt = time.monotonic() + 5 * len(points)
                self._success()
                return True
            except CloudError as exc:
                self._last_error = str(exc)
                self._next_attempt = time.monotonic() + 60
                return False
