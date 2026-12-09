"""Check the current local model API; container restart is explicitly opt-in."""
import argparse
import json
import subprocess
import time
import urllib.error
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
BASE = 'http://127.0.0.1:18801'
HEADERS = {'Content-Type': 'application/json'}


def call(path, method='GET', body=None):
    request = urllib.request.Request(BASE+path,
        data=None if body is None else json.dumps(body).encode(), method=method, headers=HEADERS)
    with urllib.request.urlopen(request, timeout=8) as response:
        return json.load(response)


def run_smoke(restart=False):
    health = call('/health')
    if health.get('status') != 'ok' or health.get('modelReady') is not True:
        raise RuntimeError('The current trained model must be ready; health alone does not establish inference readiness.')
    if call('/ready').get('status') != 'ready':
        raise RuntimeError('The readiness endpoint did not confirm the installed model.')
    result = {'status': 'pass', 'scope': 'Local API readiness; not device gameplay, inference accuracy or public cloud deployment.',
        'health': health, 'modelReadinessVerified': True, 'endpoint': BASE,
        'containerRestarted': False}
    if not restart:
        return result

    subprocess.run(['docker', 'compose', 'restart', 'api'], cwd=ROOT, check=True, capture_output=True)
    for _ in range(30):
        try:
            if call('/ready').get('status') == 'ready':
                break
        except (OSError, urllib.error.URLError):
            pass
        time.sleep(1)
    else:
        raise RuntimeError('API/model did not become ready after container restart.')
    result.update(scope='Local Docker restart and model readiness; campaign progress is device-local.',containerRestarted=True)
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--restart', action='store_true', help='Restart the api container and check real model readiness; run only in a maintenance/test window.')
    args = parser.parse_args()
    result = run_smoke(restart=args.restart)
    destination = ROOT/'evidence/Setup'
    destination.mkdir(parents=True, exist_ok=True)
    (destination/'docker-api-smoke.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
    print(json.dumps(result))


if __name__ == '__main__':
    main()
