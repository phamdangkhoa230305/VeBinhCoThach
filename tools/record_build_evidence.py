"""Record the verified APK and build inputs, so stale builds cannot pass readiness."""
from pathlib import Path
from datetime import datetime, timezone
import argparse, hashlib, json, zipfile

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT/'Unity/VeBinhCoThach'
OUT = ROOT/'evidence/Setup'

def file_hash(path):
    digest = hashlib.sha256()
    with path.open('rb') as stream:
        for block in iter(lambda: stream.read(4*1024*1024), b''):
            digest.update(block)
    return digest.hexdigest()

def inputs_hash():
    digest = hashlib.sha256()
    for folder in ['Assets', 'Packages', 'ProjectSettings']:
        for path in sorted((PROJECT/folder).rglob('*')):
            if path.is_file():
                digest.update(path.relative_to(PROJECT).as_posix().encode())
                digest.update(file_hash(path).encode())
    return digest.hexdigest()

if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--batch', action='store_true')
    args = parser.parse_args()
    marker = OUT/('android-build-result.json' if args.batch else 'android-build-mcp.json')
    report = json.loads(marker.read_text(encoding='utf-8-sig'))
    assert report.get('status') == 'pass' if args.batch else report.get('result') == 'succeeded'
    apk = ROOT/'builds/Android/VeBinhCoThach-setup.apk'
    with zipfile.ZipFile(apk) as archive:
        assert archive.testzip() is None
        assert 'lib/arm64-v8a/libil2cpp.so' in archive.namelist()
    result = {'status':'pass', 'checkedAt':datetime.now(timezone.utc).isoformat(),
        'scope':'Playable Forest and Ice APK with Archer/Cannon skills; Swamp/Fortress, Frost/Lightning gameplay and active player spells not implemented; not phone-tested',
        'apkBytes':apk.stat().st_size,'sha256':file_hash(apk),'inputSha256':inputs_hash(),
        'arm64Il2cpp':True,'zipCrcVerified':True,'buildReport':marker.name}
    (OUT/'android-verified-artifact.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
    print(json.dumps(result))
