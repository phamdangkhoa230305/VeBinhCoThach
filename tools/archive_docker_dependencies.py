"""Export only this project's images into the workspace for offline restoration."""
from pathlib import Path
import gzip, hashlib, json, shutil, subprocess

ROOT = Path(__file__).resolve().parents[1]
images = ['ve-binh-co-thach-cnm-api:latest', 'python:3.10-slim']
metadata = json.loads(subprocess.check_output(['docker', 'image', 'inspect', *images], text=True))
target = ROOT / 'dependencies/docker/ve-binh-api-cpu.tar.gz'
target.parent.mkdir(parents=True, exist_ok=True)
if shutil.disk_usage(ROOT).free < 3 * 2**30:
    raise RuntimeError('Keep at least 3 GiB free before exporting images.')
temporary = target.with_suffix('.gz.partial')
process = subprocess.Popen(['docker', 'image', 'save', *images], stdout=subprocess.PIPE)
try:
    with gzip.open(temporary, 'wb', compresslevel=3) as output:
        shutil.copyfileobj(process.stdout, output, length=4 * 1024 * 1024)
    if process.wait() != 0:
        raise RuntimeError('Docker image export failed; partial file is not a backup.')
    temporary.replace(target)
except BaseException:
    process.kill()
    process.wait()
    raise
digest = hashlib.sha256()
with target.open('rb') as source:
    for block in iter(lambda: source.read(4 * 1024 * 1024), b''):
        digest.update(block)
report = {
    'archive': target.relative_to(ROOT).as_posix(),
    'bytes': target.stat().st_size, 'sha256': digest.hexdigest(),
    'images': [{'tags': item['RepoTags'], 'id': item['Id'],
                'architecture': item['Architecture'], 'os': item['Os']}
               for item in metadata],
    'includesTrainedModel': False,
}
(ROOT / 'docs/docker-dependency-inventory.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
print(json.dumps(report, indent=2), flush=True)
