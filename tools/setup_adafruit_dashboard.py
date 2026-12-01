"""Create/update only the game's private monitoring dashboard."""
import hashlib
import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / 'backend'))
from app.adafruit import AdafruitCloud, CloudError


def main():
    config = dict(line.split('=', 1) for line in (ROOT / '.env.adafruit').read_text(encoding='utf-8-sig').splitlines()
                  if line.startswith(('ADAFRUIT_IO_USERNAME=', 'ADAFRUIT_IO_KEY=')))
    identity_path = ROOT / '.cache/game/cloud-installation.token'
    if not identity_path.exists():
        print('Start the game in Unity once before creating its dashboard.')
        return 1
    identity = hashlib.sha256(identity_path.read_text().strip().encode()).hexdigest()
    cloud = AdafruitCloud(config['ADAFRUIT_IO_USERNAME'], config['ADAFRUIT_IO_KEY'])
    key = 've-binh-co-thach'
    try:
        prefix = f'{cloud.username}/dashboards/{key}'
        result = cloud._request('GET', prefix)
        if result.status_code == 404:
            result = cloud._request('POST', f'{cloud.username}/dashboards', json={'dashboard': {
                'name': 'Vệ Binh Cổ Thạch', 'key': key, 'visibility': 'private', 'color_mode': 'dark',
                'description': 'Tiến trình chiến dịch và kết quả nhận diện nét vẽ từ game.'}})
        dashboard = result.json()
        dashboard = dashboard.get('dashboard', dashboard)
        if dashboard.get('visibility') != 'private' or dashboard.get('key') != key:
            raise CloudError('dashboard-must-be-private')
        blocks = cloud._request('GET', prefix + '/blocks').json()
        if isinstance(blocks, dict): blocks = blocks.get('blocks', [])
        wanted = [('Tiến trình chiến dịch', cloud.progress_feed(identity)), ('Nhận diện phép', 'vbc-recognition')]
        for name, feed in wanted:
            if any(item.get('name') == name for item in blocks):
                continue
            if not cloud._ensure_feed(feed, create=False):
                raise CloudError('start-game-sync-before-dashboard')
            block = cloud._request('POST', prefix + '/blocks', json={'block': {
                'name': name, 'visual_type': 'stream', 'size_x': 12, 'size_y': 4,
                'block_feeds': [{'feed_id': feed, 'group_id': 'default'}],
                'properties': {'label': name, 'showName': True, 'showTimestamp': True, 'fontSize': '14'}}})
            if block.status_code not in (200, 201): raise CloudError('block-create-failed')
        blocks = cloud._request('GET', prefix + '/blocks').json()
        if isinstance(blocks, dict): blocks = blocks.get('blocks', [])
        report = {'private': True, 'url': f'https://io.adafruit.com/{cloud.username}/dashboards/{key}',
                  'blocks': [{'name': item.get('name'), 'type': item.get('visual_type'),
                              'feeds': [entry.get('feed', {}).get('key') for entry in item.get('block_feeds', [])]} for item in blocks]}
        if len(report['blocks']) < 2 or any(not item['feeds'] for item in report['blocks']):
            raise CloudError('dashboard-feed-links-missing')
        evidence = ROOT / 'evidence/AdafruitIO-2026-12-01'
        evidence.mkdir(parents=True, exist_ok=True)
        (evidence / 'dashboard.json').write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding='utf-8')
        print(json.dumps(report, ensure_ascii=True))
        return 0
    except CloudError as exc:
        print(json.dumps({'error': str(exc)}))
        return 1
    except Exception as exc:
        print(json.dumps({'errorType': type(exc).__name__}))
        return 1
    finally:
        cloud.close()


if __name__ == '__main__':
    raise SystemExit(main())
