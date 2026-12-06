"""Verify the canonical current APK against the completed build and current inputs."""
from pathlib import Path
from datetime import datetime, timezone
import argparse, hashlib, json, zipfile, re

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / 'Unity/VeBinhCoThach'
OUT = ROOT / 'evidence/Setup'
FINGERPRINT_SCHEME = 'ordinal-v2-xr-transient'
GENERATED_PRELOADS = {'2bcd2660ca9b64942af0de543d8d7100', '29c7c53f85ad03446a764f66348248df', 'c9f956787b1d945e7b36e0516201fc76', '0945859e5a1034c2cb6dce53cb4fb899'}
SCENES = ['Bootstrap', 'MainMenu', 'LevelSelect', 'CastleHub', 'HeroSelect',
          'ForestBattle', 'IceBattle', 'SwampBattle', 'FortressBattle', 'RelicAR']

def file_hash(path):
    digest = hashlib.sha256()
    with path.open('rb') as stream:
        for block in iter(lambda: stream.read(4*1024*1024), b''):
            digest.update(block)
    return digest.hexdigest()

def input_file_hash(path, key):
    if key not in {'ProjectSettings/ProjectSettings.asset', 'Assets/_Project/ScriptableObjects/RelicMarkerLibrary.asset'}:
        return file_hash(path)
    value=path.read_text(encoding='utf-8-sig').replace('\r\n','\n')
    if key=='ProjectSettings/ProjectSettings.asset':
        def preloads(match):
            kept=[line for line in match.group().split('\n') if line.startswith('  - ') and not any('guid: '+guid in line for guid in GENERATED_PRELOADS)]
            return '  preloadedAssets:\n'+'\n'.join(kept)+'\n' if kept else '  preloadedAssets: []\n'
        value=re.sub(r'(?m)^  preloadedAssets:(?: \[\])?\n(?:  - .*\n)*',preloads,value)
    else:
        def datastore(match):
            keys=re.findall(r'(?m)^    - key: (.+)$',match.group())
            return '  m_DataStore:\n    m_Storage: []' if all(key=='com.unity.xr.arcore' for key in keys) else match.group()
        value=re.sub(r'(?ms)^  m_DataStore:.*?(?=\n  [a-zA-Z_]|\Z)',datastore,value)
    return hashlib.sha256(value.encode()).hexdigest()

def inputs_hash(project=PROJECT):
    digest = hashlib.sha256()
    # Match C# StringComparer.Ordinal on every OS; WindowsPath sorts case-insensitively.
    files = [path for folder in ['Assets', 'Packages', 'ProjectSettings']
             for path in (project/folder).rglob('*') if path.is_file()]
    for path in sorted(files, key=lambda p: p.relative_to(project).as_posix()):
        digest.update(path.relative_to(project).as_posix().encode())
        digest.update(input_file_hash(path, path.relative_to(project).as_posix()).encode())
    return digest.hexdigest()

def verify(report_path, project=PROJECT):
    report = json.loads(report_path.read_text(encoding='utf-8-sig'))
    if report.get('status') != 'pass' or report.get('result') != 'Succeeded' or report.get('errors') != 0:
        raise ValueError('The current build did not complete successfully.')
    apk = Path(report['apk']).resolve()
    canonical = (project/'Builds/Android/VeBinhCoThach-current.apk').resolve()
    if apk != canonical:
        raise ValueError('Build points to a legacy APK path; rebuild with BuildCurrentAndroid.')
    if not apk.is_file() or file_hash(apk) != report.get('sha256'):
        raise ValueError('APK is missing or differs from the completed build.')
    if report.get('inputFingerprintScheme') != FINGERPRINT_SCHEME:
        raise ValueError('Legacy input fingerprint; rebuild using the current entry point.')
    current_inputs = inputs_hash(project)
    if current_inputs != report.get('inputSha256'):
        raise ValueError('Project inputs changed after the build; rebuild before distributing.')
    if [Path(s).stem for s in report.get('scenes', [])] != SCENES:
        raise ValueError('The build scene list is incomplete or out of order.')
    with zipfile.ZipFile(apk) as archive:
        if archive.testzip() is not None or 'lib/arm64-v8a/libil2cpp.so' not in archive.namelist():
            raise ValueError('APK CRC or ARM64/IL2CPP verification failed.')
        data = archive.read('assets/bin/Data/globalgamemanagers')
        if not all(scene.encode() in data for scene in SCENES):
            raise ValueError('APK does not contain the complete campaign scene list.')
    return {'status':'pass', 'checkedAt':datetime.now(timezone.utc).isoformat(),
            'scope':'Current four-map campaign APK; artifact verification does not establish device gameplay or AR tracking.',
            'apk':str(apk), 'apkBytes':apk.stat().st_size, 'sha256':report['sha256'],
            'inputSha256':current_inputs, 'inputFingerprintScheme':FINGERPRINT_SCHEME, 'arm64Il2cpp':True, 'zipCrcVerified':True,
            'scenes':SCENES, 'development':report.get('development'),
            'version':report.get('version'), 'versionCode':report.get('versionCode'),
            'phoneTested':False, 'buildReport':str(report_path)}

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--batch', action='store_true', help='Compatibility flag; all entry points use the canonical build report.')
    parser.add_argument('--report', type=Path, default=OUT/'android-build-result.json')
    args=parser.parse_args()
    result=verify(args.report)
    OUT.mkdir(parents=True, exist_ok=True)
    (OUT/'android-verified-artifact.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
    print(json.dumps(result))

if __name__ == '__main__':
    main()
