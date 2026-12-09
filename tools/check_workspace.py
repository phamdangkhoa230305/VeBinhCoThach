"""Check this workspace without inventing trained-model or gameplay completion."""
import argparse, hashlib, json, subprocess, sys, urllib.error, urllib.request
import xml.etree.ElementTree as ET
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'evidence/Setup'
EDITOR = Path('C:/Program Files/Unity/Hub/Editor/6000.6.5f1/Editor')
REPORT = {'checkedAt': datetime.now(timezone.utc).isoformat(), 'root': str(ROOT),
          'scope': 'Current development workspace checks; device gameplay and AR tracking require separate evidence', 'checks': {},
          'notCompletedBySetup': ['device gameplay/performance and real AR tracking', 'unknown-drawing rejection evaluation', 'live HTTPS/model/cloud verification (run tools/check_https_backend.py separately)']}


def campaign_presence(project):
    foundation = project/'Assets/_Project'
    scenes = ['Bootstrap', 'MainMenu', 'LevelSelect', 'CastleHub', 'HeroSelect', 'ForestBattle', 'IceBattle', 'SwampBattle', 'FortressBattle', 'RelicAR']
    prefabs = ['ArcherTower', 'ArrowProjectile', 'HeroSelectionUI', 'Selected_hoatinh', 'Selected_frost', 'Selected_lightning'] + ['Enemy_'+kind for kind in ['slime','wolf','tortoise','beetle','bat','serpent']]
    required = [foundation/'Scenes'/(name+'.unity') for name in scenes]
    required += [foundation/'Prefabs/Gameplay'/(name+'.prefab') for name in prefabs]
    required += [foundation/'ScriptableObjects/Gameplay'/(name+'.asset') for name in scenes[5:9]]
    missing = [path.relative_to(project).as_posix() for path in required if not path.is_file()]
    return {'ok':not missing, 'scenes':len(scenes), 'requiredGameplayPrefabs':len(prefabs),
            'visualPrefabs':len(list((foundation/'Prefabs').glob('*.prefab'))), 'missing':missing}


def command(name, args, timeout=180):
    try:
        result = subprocess.run(args, cwd=ROOT, capture_output=True, text=True,
                                encoding='utf-8', errors='replace', timeout=timeout)
        (OUT / (name+'.log')).write_text(result.stdout+'\n'+result.stderr, encoding='utf-8')
        REPORT['checks'][name] = {'ok': result.returncode == 0, 'exitCode': result.returncode}
        return result.stdout.strip() if result.returncode == 0 else None
    except (OSError, subprocess.TimeoutExpired) as exc:
        REPORT['checks'][name] = {'ok': False, 'error': type(exc).__name__}
        return None


def xml_result(name, filename):
    path = OUT / filename
    if not path.is_file():
        REPORT['checks'][name] = {'ok': False, 'error': 'result missing'}
        return
    node = ET.parse(path).getroot()
    failed = int(node.attrib.get('failed', node.attrib.get('failures', 0))) + int(node.attrib.get('errors', 0))
    count = int(node.attrib.get('total', node.attrib.get('tests', 0)))
    REPORT['checks'][name] = {'ok': failed == 0 and count > 0, 'tests': count, 'failed': failed}


def build_checks():
    for name, mode in [('unityEditMode', 'editmode'), ('unityPlayMode', 'playmode')]:
        report = OUT/('unity-mcp-'+mode+'.json')
        xml = OUT/('unity-'+mode+'.xml')
        if report.exists() and (not xml.exists() or report.stat().st_mtime >= xml.stat().st_mtime):
            data = json.loads(report.read_text(encoding='utf-8-sig'))
            summary = data.get('result', {}).get('summary', {})
            REPORT['checks'][name] = {'ok': data.get('status') == 'succeeded' and summary.get('failed') == 0 and summary.get('passed', 0) > 0,
                'tests': summary.get('total', 0), 'failed': summary.get('failed'), 'via': 'Unity MCP', 'finishedUnixMs': data.get('finished_unix_ms')}
        else:
            xml_result(name, 'unity-'+mode+'.xml')
    apk = ROOT/'Unity/VeBinhCoThach/Builds/Android/VeBinhCoThach-current.apk'
    REPORT['checks']['androidCurrentBuild'] = {'ok': apk.is_file() and apk.stat().st_size > 0,
        'bytes': apk.stat().st_size if apk.exists() else 0, 'phoneTested': False}
    marker = OUT/'android-verified-artifact.json'
    if marker.exists() and apk.exists():
        from record_build_evidence import file_hash, inputs_hash
        verified = json.loads(marker.read_text(encoding='utf-8-sig'))
        REPORT['checks']['androidCurrentBuild']['ok'] = verified.get('status') == 'pass' and verified.get('sha256') == file_hash(apk) and verified.get('inputSha256') == inputs_hash()
        REPORT['checks']['androidCurrentBuild']['matchesCurrentInputs'] = REPORT['checks']['androidCurrentBuild']['ok']
    else:
        REPORT['checks']['androidCurrentBuild']['ok'] = False
        REPORT['checks']['androidCurrentBuild']['error'] = 'Verified artifact evidence missing; record the successful current build first.'
    gradle_log = OUT/'gradle-offline-check.log' 
    REPORT['checks']['androidOfflineBuild'] = {'ok': gradle_log.exists() and 'BUILD SUCCESSFUL' in gradle_log.read_text(encoding='utf-8', errors='replace')}


def finish():
    REPORT['status'] = 'pass' if all(c['ok'] for c in REPORT['checks'].values()) else 'fail'
    (OUT/'workspace-readiness.json').write_text(json.dumps(REPORT, indent=2), encoding='utf-8')
    print(json.dumps(REPORT, indent=2))
    return 0 if REPORT['status'] == 'pass' else 1


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--skip-docker', action='store_true')
    parser.add_argument('--defer-build', action='store_true')
    parser.add_argument('--finalize-build', action='store_true')
    args = parser.parse_args()
    if args.finalize_build:
        prior = json.loads((OUT/'workspace-readiness.json').read_text(encoding='utf-8'))
        assert Path(prior['root']).resolve() == ROOT.resolve()
        assert prior.get('buildChecksDeferred') is True
        REPORT.clear(); REPORT.update(prior)
        REPORT['buildChecksDeferred'] = False
        REPORT['checkedAt'] = datetime.now(timezone.utc).isoformat()
        build_checks()
        return finish()
    OUT.mkdir(parents=True, exist_ok=True)
    expected = json.loads((ROOT/'docs/dependency-download-inventory.json').read_text(encoding='utf-8'))
    missing = []
    for item in expected['files']:
        p = ROOT/item['path']
        if not p.is_file() or p.stat().st_size != item['bytes']:
            missing.append(item['path'])
            continue
        digest = hashlib.sha256()
        with p.open('rb') as stream:
            for block in iter(lambda: stream.read(4*1024*1024), b''):
                digest.update(block)
        if digest.hexdigest() != item['sha256']: missing.append(item['path'])
    project = ROOT/'Unity/VeBinhCoThach'
    lock = json.loads((project/'Packages/packages-lock.json').read_text(encoding='utf-8-sig'))['dependencies']
    inventory = json.loads((ROOT/'docs/unity-dependency-inventory.json').read_text(encoding='utf-8-sig'))
    packages = {item['name']: item for item in inventory['packages']}
    mismatch = [name for name, item in lock.items() if name not in packages or packages[name].get('lockVersion') != item['version'] or packages[name].get('lockHash') != item.get('hash') or not (ROOT/packages[name]['archive']).exists()]
    required = {'com.coplaydev.unity-mcp', 'com.unity.render-pipelines.universal', 'com.unity.xr.arfoundation', 'com.unity.xr.arcore', 'com.unity.xr.management'}
    REPORT['checks']['unityResolvedPackages'] = {'ok': required.issubset(lock) and not mismatch,
        'resolved': len(lock), 'archived': len(packages), 'missingOrChanged': mismatch, 'mcpRetained': 'com.coplaydev.unity-mcp' in lock}
    foundation = project/'Assets/_Project'
    scenes = ['Bootstrap', 'MainMenu', 'LevelSelect', 'CastleHub', 'HeroSelect', 'ForestBattle', 'IceBattle', 'SwampBattle', 'FortressBattle', 'RelicAR']
    mcp_path = OUT/'unity-mcp-configuration.json'
    if mcp_path.exists():
        mcp = json.loads(mcp_path.read_text(encoding='utf-8-sig'))
        REPORT['checks']['unityMcpConfiguration'] = {'ok': Path(mcp.get('project', '')).resolve() == (project/'Assets').resolve() and mcp.get('target') == 'Android' and mcp.get('apiUrl') == 'http://127.0.0.1:18801' and all(('Assets/_Project/Scenes/'+name+'.unity') in (project/'ProjectSettings/EditorBuildSettings.asset').read_text(encoding='utf-8-sig') for name in scenes),
            'evidence': mcp_path.name, 'version': mcp.get('mcpVersion'), 'target': mcp.get('target')}
    else:
        REPORT['checks']['unityMcpConfiguration'] = {'ok': False, 'error': 'Current MCP configuration evidence missing'}
    REPORT['checks']['unityCampaignPresent'] = campaign_presence(project)
    REPORT['checks']['offlineArchives'] = {'ok': not missing, 'files': len(expected['files']),
                                          'bytes': expected['totalBytes'], 'missingOrChanged': missing}
    command('asset-verification', [str(ROOT/'.venv/Scripts/python.exe'), 'tools/validate_assets.py'])
    for folder, label in [('.venv', 'backend'), ('.venv-ml', 'ml')]:
        py = str(ROOT/folder/'Scripts/python.exe')
        command(label+'-pip-check', [py, '-m', 'pip', 'check'])
        output = command(label+'-interpreter', [py, '-c',
            'import sys,json;print(json.dumps({"prefix":sys.prefix,"python":sys.version.split()[0]}))'])
        if output:
            info = json.loads(output)
            REPORT['checks'][label+'-interpreter'].update(info)
            REPORT['checks'][label+'-interpreter']['ok'] = Path(info['prefix']).resolve() == (ROOT/folder).resolve()
    py = str(ROOT/'.venv/Scripts/python.exe')
    command('backend-tests', [py, '-m', 'pytest', 'backend/tests', '-q', '-o', 'pythonpath=backend',
                             '--basetemp='+str(ROOT/'.cache/pytest'),
                             '--junitxml='+str(OUT/'backend-tests.xml')])
    command('ml-offline-resolution', [str(ROOT/'.venv-ml/Scripts/python.exe'), '-m', 'pip', 'install',
        '--dry-run', '--ignore-installed', '--no-index', '--find-links', str(ROOT/'dependencies/python/windows-cp310'),
        '--report', str(OUT/'python-windows-offline-resolve.json'), '-r', 'backend/requirements-full-windows.lock.txt'])
    forward = ('import tensorflow as tf,json; '
               'net=tf.keras.Sequential([tf.keras.layers.Input((64,64,1)),tf.keras.layers.Conv2D(4,3,activation="relu"),'
               'tf.keras.layers.GlobalAveragePooling2D(),tf.keras.layers.Dense(4)]); '
               'print(json.dumps({"tensorflow":tf.__version__,"keras":tf.keras.__version__, '
               '"untrainedForwardShape":list(net(tf.zeros((1,64,64,1))).shape),"trained":False}))')
    output = command('tensorflow-runtime', [str(ROOT/'.venv-ml/Scripts/python.exe'), '-c', forward])
    if output: REPORT['checks']['tensorflow-runtime'].update(json.loads(output.splitlines()[-1]))
    command('drawing-tool-tk', [py, '-c', 'import tkinter;print(tkinter.Tcl().eval("info patchlevel"))'])
    android = EDITOR/'Data/PlaybackEngines/AndroidPlayer'
    REPORT['checks']['externalPrerequisites'] = {
        'ok': all(p.exists() for p in [EDITOR/'Unity.exe',android/'SDK',android/'NDK',android/'OpenJDK/bin/java.exe']),
        'unityVersion': '6000.6.5f1', 'androidSupportPresent': (android/'SDK').exists(),
        'reusedExistingApplications': True, 'systemConfigurationChanged': False}
    if not args.defer_build:
        build_checks()
    else:
        REPORT['buildChecksDeferred'] = True
    command('docker-compose-config', ['docker', 'compose', 'config', '--quiet'])
    if not args.skip_docker:
        container = command('docker-container', ['docker', 'compose', 'ps', '-q', 'api'])
        if container:
            command('docker-pip-check', ['docker', 'exec', container, 'python', '-m', 'pip', 'check'])
            output = command('docker-tensorflow-runtime', ['docker', 'exec', container, 'python', '-c', forward])
            if output: REPORT['checks']['docker-tensorflow-runtime'].update(json.loads(output.splitlines()[-1]))
        else:
            REPORT['checks']['docker-container'] = {'ok': False, 'error': 'workspace API container not running'}
        try:
            with urllib.request.urlopen('http://127.0.0.1:18801/health', timeout=10) as response:
                health = json.load(response)
            REPORT['checks']['localApiHealth'] = {'ok': health['status'] == 'ok', 'health': health, 'publicDeployment': False}
            try:
                with urllib.request.urlopen('http://127.0.0.1:18801/ready', timeout=10) as response: code = response.status
            except urllib.error.HTTPError as exc: code = exc.code
            REPORT['checks']['modelReadinessContract'] = {'ok': code == (200 if health.get('modelReady') else 503), 'httpStatus': code,
                'trainedModelExists': (ROOT/'backend/models/gesture.keras').exists()}
        except OSError as exc:
            REPORT['checks']['localApiHealth'] = {'ok': False, 'error': type(exc).__name__}
    return finish()

if __name__ == '__main__':
    sys.exit(main())
