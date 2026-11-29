"""Validate retained map/UI originals, selected Unity animations and the sole current viewer."""
from pathlib import Path
import hashlib,json,re
root=Path(__file__).resolve().parents[1]
project=root/'Unity/VeBinhCoThach'
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
manifest=json.loads((root/'docs/asset-import-manifest.json').read_text(encoding='utf-8'))
for row in manifest['files']:
 original=root/manifest['source']/row['source'];asset=project/row['asset']
 assert original.is_file() and asset.is_file(),row['source']
 assert sha(asset)==row['sha256']==sha(original),row['asset']
selected_manifest=json.loads((root/'docs/selected-animation-import-manifest.json').read_text(encoding='utf-8'))
for row in selected_manifest['files']:assert sha(project/row['asset'])==row['sha256'],row['asset']
snapshot=project/selected_manifest['sourceSnapshot'];selected=json.loads(snapshot.read_text(encoding='utf-8'))
assert sha(snapshot)==selected_manifest['sourceSnapshotSha256']
assert len(selected['clips'])==52
required={f'{owner}_{state}' for owner in ['archer','hoatinh','frost','lightning'] for state in ['idle','attack','skill']}
required.update(f'{owner}_{state}' for owner in ['beetle','wolf','tortoise','bat','serpent','slime'] for state in ['move','hit','death','frozen'])
assert required.issubset({c['id'] for c in selected['clips']})
for clip in selected['clips']:
 assert abs(sum(f['duration'] for f in clip['frames'])-clip['duration'])<1e-4,clip['id']
 assert all(f['duration']>0 for f in clip['frames'])
for index,id in enumerate(['forest','ice','swamp','fortress']):
 text=(project/f'Assets/_Project/ScriptableObjects/Levels/{id}.asset').read_text(encoding='utf-8-sig')
 pads=text.split('  _pads:',1)[1].split('  _routes:',1)[0].count('{x:')
 gates=int(re.search(r'_gateCount:\s*(\d+)',text).group(1))
 assert pads==[8,10,12,14][index] and gates==[1,2,3,3][index],id
viewer=root/manifest['animationViewer'];catalog=json.loads((viewer/'animation-data.js').read_text(encoding='utf-8').split('=',1)[1].strip().removesuffix(';'))
assert catalog['clips']==selected['clips'],'Viewer differs from selected Unity source'
viewer_manifest=json.loads((viewer/'asset-manifest.json').read_text(encoding='utf-8'))
for row in viewer_manifest['assets']:assert sha(viewer/row['file'])==row['sha256'],row['file']
result={'status':'pass','revision':selected['revision'],'sourceClips':52,'atlasesVerified':len(selected_manifest['files']),'sourceFrames':sum(len(c['frames']) for c in selected['clips']),'maps':4,'mapAndUiOriginalsVerified':len(manifest['files']),'currentViewer':manifest['animationViewer'],'legacyAnimationSourcesRemoved':manifest.get('legacyAnimationSourcesRemoved',False)}
(root/'evidence/Setup/asset-verification.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
(root/'evidence/AnimationCleanup/asset-verification.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(result))
