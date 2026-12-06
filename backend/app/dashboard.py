"""Derived monitoring values; original progress/recognition snapshots stay intact."""
import math
from datetime import datetime, timedelta, timezone

CONFIDENCE_FEED = 'vbc-confidence'
RECOGNITION_TEXT_FEED = 'vbc-recognition-display'
CAMPAIGN_TEXT_FEED = 'vbc-campaign-display'
DISPLAY_FEEDS = (CONFIDENCE_FEED, RECOGNITION_TEXT_FEED, CAMPAIGN_TEXT_FEED)
SPELLS = {
    'meteor': ('Thiên Thạch', 'Tam giác'),
    'wind': ('Bão Gió', 'Zíc zắc'),
    'barrier': ('Kết Giới', 'Hình tròn'),
}
LEVEL_NAMES = (
    ('forest', 'Rừng Cổ Thạch'), ('ice', 'Thung Lũng Băng'),
    ('swamp', 'Đầm Lầy U Ám'), ('fortress', 'Pháo Đài Hắc Ám'),
)
SAIGON = timezone(timedelta(hours=7))


def recognition_values(value):
    confidence = value.get('confidence')
    if (value.get('label') not in SPELLS or type(value.get('accepted')) is not bool
            or isinstance(confidence, bool) or not isinstance(confidence, (int, float))
            or not math.isfinite(confidence) or not 0 <= confidence <= 1):
        raise ValueError('Invalid recognition snapshot for monitoring.')
    when = datetime.fromisoformat(value['at'].replace('Z', '+00:00'))
    if when.tzinfo is None:
        raise ValueError('Recognition timestamp must have a timezone.')
    name, symbol = SPELLS[value['label']]
    percent = round(confidence * 100, 3)
    shown = f'{percent:.2f}'.replace('.', ',')
    decision = 'Chấp nhận' if value['accepted'] else 'Từ chối'
    text = (f'{name} · {decision}\n'
            f'{symbol}  |  Độ tin cậy: {shown}%\n'
            f'{when.astimezone(SAIGON):%d/%m/%Y · %H:%M:%S} (GMT+7)')
    return {CONFIDENCE_FEED: percent, RECOGNITION_TEXT_FEED: text}


def campaign_text(value):
    completed = value.get('completedLevels')
    if not isinstance(completed, list) or completed != [key for key, _ in LEVEL_NAMES][:len(completed)]:
        raise ValueError('Invalid sequential campaign snapshot for monitoring.')
    lines = [f'Đã chinh phục {len(completed)} / 4 ải', '']
    for index, (key, name) in enumerate(LEVEL_NAMES):
        status = ('Đã chinh phục' if key in completed else
                  'Sẵn sàng' if index == len(completed) else 'Chưa mở')
        lines.append(f'{index + 1:02d}  {name}  —  {status}')
    return '\n'.join(lines)
