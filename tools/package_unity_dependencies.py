"""Archive the resolved package sources without changing the live Unity manifest."""
from pathlib import Path
import json,tarfile,shutil,hashlib

ROOT=Path(__file__).resolve().parents[1]
PROJECT=ROOT/'Unity/VeBinhCoThach'
EDITOR=Path('C:/Program Files/Unity/Hub/Editor/6000.6.5f1/Editor/Data/Resources/PackageManager')
def digest(p):
    h=hashlib.sha256()
    with p.open('rb') as stream:
        for block in iter(lambda:stream.read(4*1024*1024),b''):h.update(block)
    return h.hexdigest()
lock=json.loads((PROJECT/'Packages/packages-lock.json').read_text(encoding='utf-8'))['dependencies']
actual={}
for directory in (PROJECT/'Library/PackageCache').iterdir():
    if directory.is_dir() and (directory/'package.json').exists():
        metadata=json.loads((directory/'package.json').read_text(encoding='utf-8-sig'));actual[metadata['name']]=(directory,metadata)
output=ROOT/'dependencies/unity';output.mkdir(parents=True,exist_ok=True);records=[]
inventory_path=ROOT/'docs/unity-dependency-inventory.json'
previous={r['name']:r for r in json.loads(inventory_path.read_text(encoding='utf-8-sig'))['packages']} if inventory_path.exists() else {}
for name,item in lock.items():
    if name not in actual:raise RuntimeError('Resolved package source missing: '+name)
    folder,metadata=actual[name]
    target=output/(name+'-'+metadata['version']+'.tgz')
    # Official bundled registry archives retain their signatures when available.
    bundled=EDITOR/'Editor'/target.name
    if not target.exists() or (item['source']=='git' and previous.get(name,{}).get('lockHash')!=item.get('hash')):
        if bundled.is_file():shutil.copy2(bundled,target);kind='official-bundled-archive'
        else:
            if shutil.disk_usage(ROOT).free < 1.5*2**30:raise RuntimeError('Not enough space to keep 1.5 GiB development headroom.')
            with tarfile.open(target,'w:gz',compresslevel=6) as archive:archive.add(folder,arcname='package')
            kind='resolved-source-snapshot'
    else:kind='existing-archive'
    with tarfile.open(target) as archive:
        source_metadata=json.loads(archive.extractfile('package/package.json').read().decode('utf-8-sig'))
        assert source_metadata['name']==name and source_metadata['version']==metadata['version']
    records.append({'name':name,'version':metadata['version'],'lockVersion':item['version'],'lockHash':item.get('hash'),'source':item['source'],'archive':target.relative_to(ROOT).as_posix(),'archiveKind':kind,'bytes':target.stat().st_size,'sha256':digest(target)})
(ROOT/'docs/unity-dependency-inventory.json').write_text(json.dumps({'packageCount':len(records),'packages':records},indent=2),encoding='utf-8')
print(json.dumps({'unityPackagesArchived':len(records),'bytes':sum(r['bytes'] for r in records)}))
