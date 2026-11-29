"""Record on-disk offline dependencies with hashes, without changing them."""
from pathlib import Path
import hashlib, json

ROOT=Path(__file__).resolve().parents[1]
records=[]
for path in sorted((ROOT/'dependencies').rglob('*')):
    if not path.is_file() or path.suffix=='.partial':
        continue
    digest=hashlib.sha256()
    with path.open('rb') as stream:
        for block in iter(lambda:stream.read(4*1024*1024),b''):
            digest.update(block)
    records.append({'path':path.relative_to(ROOT).as_posix(),'bytes':path.stat().st_size,'sha256':digest.hexdigest()})
groups={}
for row in records:
    group='/'.join(row['path'].split('/')[:-1])
    item=groups.setdefault(group,{'files':0,'bytes':0})
    item['files']+=1
    item['bytes']+=row['bytes']
report={'scope':'Project dependency archives; installed applications and trained weights are not included',
        'totalFiles':len(records),'totalBytes':sum(row['bytes'] for row in records),'groups':groups,'files':records}
(ROOT/'docs/dependency-download-inventory.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps({'totalFiles':report['totalFiles'],'totalBytes':report['totalBytes'],'groups':groups},indent=2))
