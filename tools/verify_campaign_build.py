"""Verify the four-map Android build against its actual Unity MCP job result."""
from pathlib import Path
from datetime import datetime,timezone
import hashlib,json,zipfile
from record_build_evidence import inputs_hash
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'evidence/FourMapCampaign'
def digest(path):
 h=hashlib.sha256()
 with path.open('rb') as f:
  for block in iter(lambda:f.read(4*1024*1024),b''):h.update(block)
 return h.hexdigest()
def verify():
 report=json.loads((OUT/'android-build-final.json').read_text(encoding='utf-8-sig'))
 data=report['structuredContent']['data']
 assert data['result']=='succeeded',data
 expected=json.loads((OUT/'android-build-inputs.json').read_text(encoding='utf-8'))
 assert expected['jobId']==data['job_id'],'Wrong build job'
 current=inputs_hash()
 assert current==expected['postBuildInputSha256'],'Project inputs changed since build; build again before verifying'
 apk=Path(data['output_path']).resolve()
 assert apk.is_relative_to((ROOT/'builds/Android').resolve()) and apk.is_file()
 with zipfile.ZipFile(apk) as z:
  assert z.testzip() is None,'APK ZIP CRC failure'
  assert 'lib/arm64-v8a/libil2cpp.so' in z.namelist(),'Missing Android ARM64/IL2CPP runtime'
  raw=z.read('assets/bin/Data/globalgamemanagers')
  for scene in ['ForestBattle','IceBattle','SwampBattle','FortressBattle']:
   assert scene.encode() in raw,'Missing built scene '+scene
 result={'status':'pass','checkedAt':datetime.now(timezone.utc).isoformat(),'apk':str(apk),'apkBytes':apk.stat().st_size,'sha256':digest(apk),'inputSha256':current,'arm64Il2cpp':True,'zipCrcVerified':True,'fourBattleScenesInApk':True,'buildJobId':data['job_id'],'phoneTested':False,'scope':'Four-map campaign, current selected animations; Android build verified, no device run claimed'}
 (OUT/'android-verified-artifact.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
 print(json.dumps(result))
if __name__=='__main__':verify()
