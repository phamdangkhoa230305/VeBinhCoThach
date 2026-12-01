"""Live, private Adafruit write/read probe. Never emits keys or server bodies."""
import json
import sys
from datetime import datetime, timezone
from pathlib import Path
from uuid import uuid4

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / 'backend'))
from app.adafruit import AdafruitCloud, CloudError


def main():
    config = ROOT / '.env.adafruit'
    if not config.exists():
        print('Run tools/Setup-Adafruit.ps1 before this check.')
        return 1
    values = dict(line.split('=', 1) for line in config.read_text(encoding='utf-8-sig').splitlines()
                  if line.startswith(('ADAFRUIT_IO_USERNAME=', 'ADAFRUIT_IO_KEY=')))
    cloud = AdafruitCloud(values.get('ADAFRUIT_IO_USERNAME', ''), values.get('ADAFRUIT_IO_KEY', ''))
    result = {'provider': 'adafruit-io', 'at': datetime.now(timezone.utc).isoformat(),
              'feed': 'vbc-recognition', 'live': True, 'passed': False}
    try:
        if not cloud.configured:
            raise CloudError('missing-configuration')
        cloud._ensure_feed(result['feed'], create=True)
        value = {'schema': 1, 'kind': 'connection-check', 'requestId': str(uuid4()), 'at': result['at']}
        written = cloud._request('POST', f"{cloud.username}/feeds/{result['feed']}/data",
                                 json={'value': json.dumps(value, separators=(',', ':'))})
        if written.status_code not in (200, 201) or cloud._last(result['feed']) != value:
            raise CloudError('readback-mismatch')
        result.update(passed=True, writeStatus=written.status_code, readbackMatched=True,
                      private=True, requestId=value['requestId'])
    except CloudError as exc:
        result['error'] = str(exc)
    except Exception as exc:
        result['error'] = type(exc).__name__
    finally:
        cloud.close()
    directory = ROOT / 'evidence' / 'AdafruitIO-2026-12-01'
    directory.mkdir(parents=True, exist_ok=True)
    (directory / 'live-probe.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
    print(json.dumps(result))
    return 0 if result['passed'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
