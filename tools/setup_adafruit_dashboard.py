"""Install the approved private analysis dashboard, using real existing game records.

No feeds or data are deleted. Old stream blocks are updated in place. Historical
confidence is derived from stored recognition snapshots, never sample/mock values.
"""
import argparse
import hashlib
import json
import re
import sys
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / 'backend'))
from app.adafruit import AdafruitCloud, CloudError
from app.dashboard import (CONFIDENCE_FEED, THRESHOLD_FEED, RECOGNITION_TEXT_FEED, CAMPAIGN_TEXT_FEED,
                           DISPLAY_FEEDS, recognition_values, campaign_text)

KEY = 've-binh-co-thach'
CONFIDENCE_CHART_NAME = 'Độ tin cậy nhận diện · Ngưỡng chấp nhận ≥ 55%'


def block_specs():
    # The live Adafruit frontend falls back to a JSON dump for rich_text blocks.
    # Use native static text blocks even though the API accepts rich_text.
    common = {'showName': True, 'showGroupName': False, 'fontColor': '#18313c',
              'backgroundColor': '#14242c', 'backgroundColorLight': '#ffffff'}
    def block(name, kind, x, y, w, h, feed=None, **properties):
        return {'name': name, 'visual_type': kind, 'column': x, 'row': y, 'size_x': w, 'size_y': h,
                'block_feeds': [{'feed_id': feed, 'group_id': 'default'}] if feed else [],
                'properties': {**common, **properties}}
    specs = [
        block('Trung tâm phân tích', 'text', 0, 0, 12, 1,
              showName=False, static=True, value='TRUNG TÂM PHÂN TÍCH', text='TRUNG TÂM PHÂN TÍCH',
              label='Vệ Binh Cổ Thạch', fontSize='32', fontColor='#18313c'),
        block(CONFIDENCE_CHART_NAME, 'line_chart', 0, 1, 8, 4, CONFIDENCE_FEED,
              xAxisLabel='Thời gian', yAxisLabel='Độ tin cậy (%)', yAxisMin='0', yAxisMax='100',
              historyHours='1', rawDataOnly='yes', gridLines='yes', decimalPlaces='2', feedKeyLegend=False),
        block('Độ tin cậy mới nhất', 'gauge', 8, 1, 4, 4, CONFIDENCE_FEED,
              minValue='0', maxValue='100', minWarning='55', maxWarning='101', ringWidth='12',
              label='Độ tin cậy (%)', decimalPlaces='2', showIcon=False, fillColor='#75cbb9'),
        block('Tiến trình chiến dịch', 'multiline_text', 0, 5, 8, 3, CAMPAIGN_TEXT_FEED,
              fontSize='20', showTimestamp=True, preformatted=False, static=False),
        block('Kết quả mới nhất', 'multiline_text', 8, 5, 4, 3, RECOGNITION_TEXT_FEED,
              fontSize='20', showTimestamp=True, preformatted=False, static=False),
        block('Nhận diện gần đây', 'stream', 0, 8, 12, 3, RECOGNITION_TEXT_FEED,
              fontSize='16', showTimestamp=True, errors='no', showLocation='no'),
        block('Ghi chú dữ liệu', 'multiline_text', 0, 11, 12, 1, showName=False,
              static=True, preformatted=False, fontSize='14',
              value='Ngưỡng chấp nhận: 55% · Confidence là độ tin cậy từng dự đoán, không phải accuracy của model.',
              text='Ngưỡng chấp nhận: 55% · Confidence là độ tin cậy từng dự đoán, không phải accuracy của model.'),
    ]

    chart = specs[1]
    chart['block_feeds'].append({'feed_id': THRESHOLD_FEED, 'group_id': 'default'})
    chart['properties'].update(feedColor0='#006bd6', feedColor1='#d97706')
    return specs


def layouts(blocks):
    desktop = [{'i': str(b['id']), 'x': b['column'], 'y': b['row'], 'w': b['size_x'], 'h': b['size_y']}
               for b in blocks]
    def stacked(columns):
        y = 0
        items = []
        for b in blocks:
            items.append({'i': str(b['id']), 'x': 0, 'y': y, 'w': columns, 'h': b['size_y']})
            y += b['size_y']
        return items
    return {'xl': desktop, 'lg': desktop, 'md': desktop, 'sm': stacked(6), 'xs': stacked(4)}


def feed_list(cloud):
    result = cloud._request('GET', f'{cloud.username}/feeds').json()
    return result.get('feeds', []) if isinstance(result, dict) else result


def choose_profile(cloud, blocks):
    # Keep monitoring the same campaign as the existing dashboard, even when the
    # currently open Editor/device has a different installation identity.
    candidates = []
    for b in blocks:
        for connection in b.get('block_feeds', []):
            key = connection.get('feed', {}).get('key', '')
            if key.startswith('vbc-progress-'):
                candidates.append(key)
    for key in candidates:
        snapshot = cloud._last(key)
        identity = snapshot.get('profile', '') if isinstance(snapshot, dict) else ''
        if re.fullmatch(r'[a-f0-9]{64}', identity):
            cloud.validate_progress(snapshot, identity)
            return identity
    if cloud.dashboard_profile:
        return cloud.dashboard_profile
    token_path = ROOT / '.cache/game/cloud-installation.token'
    if not token_path.exists():
        raise CloudError('start-game-sync-before-dashboard')
    return hashlib.sha256(token_path.read_text().strip().encode()).hexdigest()


def persist_profile(identity):
    path = ROOT / '.env.adafruit'
    lines = path.read_text(encoding='utf-8-sig').splitlines()
    lines = [line for line in lines if not line.startswith('ADAFRUIT_DASHBOARD_PROFILE=')]
    lines.append('ADAFRUIT_DASHBOARD_PROFILE=' + identity)
    path.write_text('\n'.join(lines) + '\n', encoding='utf-8')


def stamp(value):
    return datetime.fromisoformat(value.replace('Z', '+00:00')).astimezone(timezone.utc).replace(microsecond=0).isoformat()


def seed_history(cloud, identity, limit=8):
    # Only project feed values are transformed; existing original records stay untouched.
    records = cloud._request('GET', f'{cloud.username}/feeds/vbc-recognition/data', params={'limit': limit}).json()
    existing = cloud._request('GET', f'{cloud.username}/feeds/{CONFIDENCE_FEED}/data', params={'limit': 100}).json()
    seen = {(stamp(r['created_at']), float(r['value'])) for r in existing}
    seeded = 0
    for record in reversed(records):
        value = json.loads(record['value'])
        display = recognition_values(value)
        when = value['at']
        signature = (stamp(when), float(display[CONFIDENCE_FEED]))
        if signature not in seen:
            cloud.publish_points(display, created_at=when)
            seeded += 1
            seen.add(signature)
    snapshot = cloud.read_progress(identity)
    if snapshot:
        current = cloud._request('GET', f'{cloud.username}/feeds/{CAMPAIGN_TEXT_FEED}/data/last')
        text = campaign_text(snapshot)
        if current.status_code == 404 or current.json().get('value') != text:
            cloud.publish_points({CAMPAIGN_TEXT_FEED: text})
    return seeded


def install(cloud, seed=False):
    prefix = f'{cloud.username}/dashboards/{KEY}'
    response = cloud._request('GET', prefix)
    if response.status_code == 404:
        response = cloud._request('POST', f'{cloud.username}/dashboards', json={'dashboard': {
            'name': 'Vệ Binh Cổ Thạch', 'key': KEY, 'visibility': 'private', 'color_mode': 'light'}})
    dashboard = response.json()
    dashboard = dashboard.get('dashboard', dashboard)
    if dashboard.get('visibility') != 'private' or dashboard.get('key') != KEY:
        raise CloudError('dashboard-must-be-private')
    original_blocks = cloud._request('GET', prefix + '/blocks').json()
    identity = choose_profile(cloud, original_blocks)
    cloud.dashboard_profile = identity
    feeds = feed_list(cloud)
    missing = set(DISPLAY_FEEDS) - {f['key'] for f in feeds}
    if len(feeds) + len(missing) > 10:
        raise CloudError('not-enough-free-feed-slots-no-feeds-deleted')
    names = {CONFIDENCE_FEED: 'Độ tin cậy (%)', THRESHOLD_FEED: 'Ngưỡng chấp nhận (%)', RECOGNITION_TEXT_FEED: 'Kết quả nhận diện',
             CAMPAIGN_TEXT_FEED: 'Tiến trình 4 ải'}
    for feed in DISPLAY_FEEDS:
        cloud._ensure_feed(feed, create=True)
        cloud._request('PUT', f'{cloud.username}/feeds/{feed}', json={'feed': {
            'name': names[feed], 'description': 'Vệ Binh Cổ Thạch · Dữ liệu hiển thị từ snapshot thật',
            'unit_symbol': '%' if feed in (CONFIDENCE_FEED, THRESHOLD_FEED) else None}})
    cloud._request('PUT', prefix, json={'dashboard': {
        'name': 'Vệ Binh Cổ Thạch', 'description': 'Trung tâm phân tích · Nhận diện phép và tiến trình chiến dịch',
        'color_mode': 'light', 'block_borders': True, 'allow_overlap': False, 'show_header': False}})
    blocks = []
    for spec in block_specs():
        aliases = {spec['name']}
        if spec['name'] == CONFIDENCE_CHART_NAME:
            aliases.add('Độ tin cậy nhận diện')
        if spec['name'] == 'Nhận diện gần đây':
            aliases.add('Nhận diện phép')
        matches = [b for b in original_blocks if b.get('name') in aliases]
        if len(matches) > 1:
            raise CloudError('duplicate-dashboard-blocks-review-required')
        url = prefix + '/blocks' + ('/' + str(matches[0]['id']) if matches else '')
        result = cloud._request('PUT' if matches else 'POST', url, json={'block': spec})
        if result.status_code not in (200, 201):
            raise CloudError('block-update-failed')
        installed = result.json()
        blocks.append({**spec, 'id': installed['id']})
    known = {b['id'] for b in blocks}
    # Preserve unrelated blocks rather than silently removing them from the layout.
    extras = [b for b in original_blocks if b['id'] not in known]
    for index, b in enumerate(extras):
        blocks.append({**b, 'column': 0, 'row': 12 + index * 4, 'size_x': 12, 'size_y': b.get('size_y') or 4})
    cloud._request('POST', prefix + '/update_layouts', json={'layouts': layouts(blocks)})
    persist_profile(identity)
    seeded = seed_history(cloud, identity) if seed else 0
    verified = cloud._request('GET', prefix).json()
    verified_blocks = cloud._request('GET', prefix + '/blocks').json()
    if verified.get('visibility') != 'private':
        raise CloudError('dashboard-privacy-changed')
    for b in verified_blocks:
        if b['id'] not in known:
            continue
        expected = next(s for s in blocks if s['id'] == b['id'])
        if b['visual_type'] != expected['visual_type']:
            raise CloudError('dashboard-block-type-mismatch')
        expected_feeds = {f['feed_id'] for f in expected['block_feeds']}
        actual_feeds = {f['feed']['key'] for f in b['block_feeds']}
        if expected_feeds != actual_feeds:
            raise CloudError('dashboard-feed-links-mismatch')
    return {'private': True, 'url': f'https://io.adafruit.com/{cloud.username}/dashboards/{KEY}',
            'profilePrefix': identity[:16], 'feedCount': len(feed_list(cloud)),
            'historicalRealRecognitionRecordsSeeded': seeded,
            'blocks': [{'id': b['id'], 'name': b['name'], 'type': b['visual_type']} for b in verified_blocks],
            'layouts': verified.get('layouts'), 'noOriginalFeedsOrDataDeleted': True}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--seed-history', action='store_true', help='Transform up to 8 existing real snapshots, preserving timestamps.')
    args = parser.parse_args()
    config = dict(line.split('=', 1) for line in (ROOT / '.env.adafruit').read_text(encoding='utf-8-sig').splitlines()
                  if line.startswith(('ADAFRUIT_IO_USERNAME=', 'ADAFRUIT_IO_KEY=', 'ADAFRUIT_DASHBOARD_PROFILE=')))
    cloud = AdafruitCloud(config['ADAFRUIT_IO_USERNAME'], config['ADAFRUIT_IO_KEY'],
                          dashboard_profile=config.get('ADAFRUIT_DASHBOARD_PROFILE', ''))
    try:
        report = install(cloud, seed=args.seed_history)
        evidence = ROOT / 'evidence/AdafruitDashboard-2026-12-07'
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
