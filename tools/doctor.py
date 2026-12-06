"""Read-only checks for the configured development environment."""
import argparse,json,subprocess,urllib.request,xml.etree.ElementTree as ET
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
EDITOR=Path('C:/Program Files/Unity/Hub/Editor/6000.6.5f1/Editor')
def run(command):
    try:
        result=subprocess.run(command,cwd=ROOT,capture_output=True,text=True,encoding='utf-8',errors='replace',timeout=12)
        return {'ok':result.returncode==0,'summary':(result.stdout or result.stderr).strip()[:200]}
    except (OSError,subprocess.TimeoutExpired) as exc:return {'ok':False,'summary':type(exc).__name__}
def test_result(path):
    if not path.exists():return {'status':'not-run'}
    node=ET.parse(path).getroot()
    if node.tag=='testsuites':node=node.find('testsuite')
    failures=int(node.attrib.get('failures',node.attrib.get('failed',0)))+int(node.attrib.get('errors',0))
    return {'status':'pass' if failures==0 else 'fail','count':int(node.attrib.get('tests',node.attrib.get('total',0)))}
def main():
    report={
        'scope':'Development setup; not completion of gameplay, AR tracking, cloud or trained deep learning',
        'unityEditor':(EDITOR/'Unity.exe').exists(),
        'androidSdk':(EDITOR/'Data/PlaybackEngines/AndroidPlayer/SDK').is_dir(),
        'androidNdk':(EDITOR/'Data/PlaybackEngines/AndroidPlayer/NDK').is_dir(),
        'androidJdk':(EDITOR/'Data/PlaybackEngines/AndroidPlayer/OpenJDK').is_dir(),
        'backendVenv':(ROOT/'.venv/Scripts/python.exe').exists(),
        'mlVenv':(ROOT/'.venv-ml/Scripts/python.exe').exists(),
        'docker':run(['docker','info','--format','{{.ServerVersion}}']),
        'compose':run(['docker','compose','config','--quiet']),
        'editMode':test_result(ROOT/'evidence/Setup/unity-editmode.xml'),
        'playMode':test_result(ROOT/'evidence/Setup/unity-playmode.xml'),
        'backendTests':test_result(ROOT/'evidence/Setup/backend-tests.xml'),
        'apkExists':(ROOT/'Unity/VeBinhCoThach/Builds/Android/VeBinhCoThach-current.apk').exists(),
        'trainedModelExists':(ROOT/'backend/models/gesture.keras').exists(),
        'gitBranch':run(['git','branch','--show-current'])
    }
    try:
        with urllib.request.urlopen('http://127.0.0.1:18801/health',timeout=5) as response:report['localApi']=json.load(response)
    except OSError as exc:report['localApi']={'status':'not-running','error':type(exc).__name__}
    adb=EDITOR/'Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb.exe'
    devices=run([str(adb),'devices'])
    report['connectedAuthorizedDevices']=sum(line.endswith('\tdevice') for line in devices['summary'].splitlines()) if devices['ok'] else 0
    (ROOT/'evidence/Setup/environment-report.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
    print(json.dumps(report,indent=2))
if __name__=='__main__':main()
