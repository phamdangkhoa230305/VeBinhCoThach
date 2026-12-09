"""Verify hosted real-model inference and optional Adafruit readback, never secrets."""
import argparse
import json
import math
from pathlib import Path
import time
import urllib.error
import urllib.parse
import urllib.request
from uuid import uuid4

ROOT = Path(__file__).resolve().parents[1]
VERSION = 'gesture-quickdraw-zigzag-3class-v1'
LABELS = ['meteor', 'wind', 'barrier']


class EndpointError(RuntimeError):
    pass


class NoApiRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, request, fp, code, msg, headers, newurl):
        # Never forward Adafruit credentials or uploaded drawings to another URL.
        return None


def endpoint_url(value, allow_local=False):
    try:
        parsed = urllib.parse.urlsplit(value)
        _ = parsed.port
    except ValueError:
        raise EndpointError('Invalid API URL.') from None
    local = parsed.hostname in ('127.0.0.1', 'localhost', '::1')
    if (not parsed.hostname or parsed.username is not None or parsed.password is not None
            or parsed.query or parsed.fragment or '\\' in value
            or any(ord(c) < 33 or c.isspace() for c in value)
            or not (parsed.scheme == 'https' or allow_local and local and parsed.scheme == 'http')):
        raise EndpointError('Use HTTPS without credentials, query or fragment; HTTP is only allowed for explicit local tests.')
    return value.rstrip('/')


def request_json(url, data=None, headers=None, timeout=15):
    request = urllib.request.Request(url, data=data, headers=headers or {})
    try:
        opener = urllib.request.build_opener(NoApiRedirect)
        with opener.open(request, timeout=timeout) as response:
            if urllib.parse.urlsplit(request.full_url).scheme == 'https' and not response.url.startswith('https://'):
                raise EndpointError('HTTPS request redirected to an insecure endpoint.')
            raw = response.read(1_048_577)
        if len(raw) > 1_048_576:
            raise EndpointError('Unexpectedly large API response.')
        return json.loads(raw)
    except urllib.error.HTTPError as exc:
        raise EndpointError('API returned HTTP ' + str(exc.code) + '.') from None
    except (urllib.error.URLError, TimeoutError, OSError):
        raise EndpointError('API connection failed or timed out.') from None
    except (ValueError, UnicodeError):
        raise EndpointError('API did not return valid JSON; a sleeping host may still be starting.') from None


def check_contract(base, wait_seconds=120):
    deadline = time.monotonic() + wait_seconds
    last_error = None
    while True:
        try:
            health = request_json(base + '/health')
            ready = request_json(base + '/ready')
            if (not isinstance(health, dict) or not isinstance(ready, dict)
                    or health.get('modelReady') is not True or health.get('modelVersion') != VERSION
                    or health.get('labels') != LABELS or health.get('confidenceThreshold') != .55
                    or ready.get('status') != 'ready'):
                raise EndpointError('The approved real model and 55% threshold are not ready.')
            return health
        except EndpointError as exc:
            last_error = exc
        if time.monotonic() >= deadline:
            raise last_error
        time.sleep(2)


def symbol_png(symbol):
    from io import BytesIO
    from PIL import Image, ImageDraw
    image = Image.new('RGB', (512, 336), 'white')
    drawing = ImageDraw.Draw(image)
    if symbol == 'triangle':
        drawing.line([(160, 260), (256, 70), (352, 260), (160, 260)], fill='black', width=5)
    elif symbol == 'zigzag':
        drawing.line([(160, 70), (352, 70), (160, 168), (352, 168), (160, 260)], fill='black', width=5)
    elif symbol == 'circle':
        drawing.ellipse((171, 75, 341, 245), outline='black', width=5)
    else:
        raise EndpointError('Unknown test symbol.')
    stream = BytesIO()
    image.save(stream, format='PNG')
    return stream.getvalue()


def predict(base, symbol, label):
    request_id = str(uuid4())
    boundary = 'vbc-' + uuid4().hex
    body = (('--' + boundary + '\r\nContent-Disposition: form-data; name="image"; filename="gesture.png"\r\n'
             'Content-Type: image/png\r\n\r\n').encode() + symbol_png(symbol)
            + ('\r\n--' + boundary + '--\r\n').encode())
    result = request_json(base + '/predict?request_id=' + request_id, body,
                          {'Content-Type': 'multipart/form-data; boundary=' + boundary}, timeout=30)
    confidence = result.get('confidence')
    if (not isinstance(result, dict) or result.get('requestId') != request_id or result.get('label') != label
            or result.get('modelVersion') != VERSION or result.get('confidenceThreshold') != .55
            or isinstance(confidence, bool) or not isinstance(confidence, (float, int))
            or not math.isfinite(confidence) or not .55 <= confidence <= 1
            or result.get('accepted') is not True):
        raise EndpointError('Real-model response did not match the approved test contract.')
    return result


def cloud_readback(base, expected, verify_private_feed=False, wait_seconds=120):
    config = {}
    if verify_private_feed:
        path = ROOT / '.env.adafruit'
        if not path.is_file():
            raise EndpointError('Enter Adafruit credentials locally before requesting private-feed readback.')
        config = dict(line.split('=', 1) for line in path.read_text(encoding='utf-8-sig').splitlines()
                      if line.startswith(('ADAFRUIT_IO_USERNAME=', 'ADAFRUIT_IO_KEY=')))
        if not config.get('ADAFRUIT_IO_USERNAME') or not config.get('ADAFRUIT_IO_KEY'):
            raise EndpointError('Local Adafruit configuration is incomplete.')
    deadline = time.monotonic() + wait_seconds
    while True:
        status = request_json(base + '/cloud/status')
        if not isinstance(status, dict) or status.get('provider') != 'adafruit-io' or status.get('configured') is not True:
            raise EndpointError('Adafruit is not configured on the hosted backend.')
        matched = False
        if verify_private_feed:
            username = urllib.parse.quote(config['ADAFRUIT_IO_USERNAME'], safe='')
            try:
                record = request_json('https://io.adafruit.com/api/v2/' + username + '/feeds/vbc-recognition/data/last',
                                      headers={'X-AIO-Key': config['ADAFRUIT_IO_KEY']})
                value = json.loads(record['value'])
                matched = (value.get('requestId') == expected['requestId']
                           and value.get('label') == expected['label']
                           and value.get('modelVersion') == VERSION
                           and value.get('accepted') is True
                           and abs(value.get('confidence', -1) - expected['confidence']) < .0001)
            except (EndpointError, ValueError, KeyError, TypeError):
                matched = False
        if status.get('connected') is True and status.get('pending') == 0 and (matched or not verify_private_feed):
            return {'configured': True, 'connected': True, 'pending': 0,
                    'privateFeedReadbackVerified': matched}
        if time.monotonic() >= deadline:
            raise EndpointError('Adafruit did not confirm the latest real recognition within the wait period.')
        time.sleep(5)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--url', required=True)
    parser.add_argument('--allow-local', action='store_true')
    parser.add_argument('--require-cloud', action='store_true')
    parser.add_argument('--verify-adafruit', action='store_true')
    parser.add_argument('--output', type=Path)
    args = parser.parse_args()
    base = endpoint_url(args.url, args.allow_local)
    health = check_contract(base)
    results = [predict(base, symbol, label) for symbol, label in
               [('triangle', 'meteor'), ('zigzag', 'wind'), ('circle', 'barrier')]]
    cloud = cloud_readback(base, results[-1], args.verify_adafruit) if args.require_cloud or args.verify_adafruit else {'checked': False}
    report = {'status': 'pass', 'endpoint': base, 'modelVersion': health['modelVersion'],
              'inputSource': 'Programmatically drawn triangle/zigzag/circle sent to the real model; not phone gameplay.',
              'predictions': results, 'adafruit': cloud, 'physicalPhoneTested': False}
    if args.output:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(json.dumps(report, indent=2), encoding='utf-8')
    print(json.dumps(report))


if __name__ == '__main__':
    try:
        main()
    except EndpointError as exc:
        print(json.dumps({'status': 'failed', 'reason': str(exc)}))
        raise SystemExit(1)
