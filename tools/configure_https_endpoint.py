"""Verify a real HTTPS model endpoint before changing the Unity catalog."""
import argparse
import re
from check_https_backend import ROOT, EndpointError, check_contract, endpoint_url


def configured_catalog(text, url):
    value = endpoint_url(url)
    result, urls = re.subn(r'(?m)^(  _apiBaseUrl:).*$' , lambda m: m.group(1) + ' ' + value, text)
    result, flags = re.subn(r'(?m)^(  _developmentEndpoint:).*$' , r'\1 0', result)
    if urls != 1 or flags != 1:
        raise EndpointError('Expected exactly one API URL and development flag in ProjectCatalog.')
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--url', required=True)
    parser.add_argument('--apply', action='store_true', help='Write catalog only after real HTTPS/model checks pass.')
    args = parser.parse_args()
    url = endpoint_url(args.url)
    check_contract(url)
    path = ROOT / 'Unity/VeBinhCoThach/Assets/_Project/ScriptableObjects/ProjectCatalog.asset'
    text = path.read_text(encoding='utf-8-sig')
    updated = configured_catalog(text, url)
    if args.apply:
        path.write_text(updated, encoding='utf-8')
        print('Verified HTTPS endpoint applied. Build and verify a new APK before distributing it.')
    else:
        print('HTTPS endpoint and approved model verified. No game configuration changed; use --apply when ready to build.')


if __name__ == '__main__':
    try:
        main()
    except EndpointError as exc:
        print(str(exc))
        raise SystemExit(1)
