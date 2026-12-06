"""Package only current design previews; keep Unity/configuration out of delivery."""
from pathlib import Path
import json,zipfile,hashlib
root=Path(__file__).resolve().parents[1]/'outputs'
# Rebuild the animation-only delivery from the same current gallery first.
gallery=root/'tong-hop-animation-da-chot-31-10'
release=json.loads((root/'current-release.json').read_text(encoding='utf-8'))
animation_zip=root/'VeBinhCoThach-Animation-DaChot-31-10.zip'
with zipfile.ZipFile(animation_zip,'w',zipfile.ZIP_DEFLATED,compresslevel=5) as z:
 for p in sorted(gallery.rglob('*')):
  if p.is_file() and p.name!='delivery.json':
   relative=p.relative_to(gallery).as_posix()
   if relative=='frost-skill-preview.html':z.writestr(relative,p.read_text(encoding='utf-8').replace('../xem-thu-gio-bang/','xem-thu-gio-bang/'))
   else:z.write(p,relative)
 for p in sorted((root/'xem-thu-gio-bang').rglob('*')):
  if not p.is_file():continue
  name='xem-thu-gio-bang/'+p.relative_to(root/'xem-thu-gio-bang').as_posix()
  if p.suffix in ['.html','.css','.js','.json','.md']:
   content=p.read_text(encoding='utf-8-sig').replace('../tong-hop-animation-da-chot-31-10/','../')
   z.writestr(name,content)
  else:z.write(p,name)
with zipfile.ZipFile(animation_zip) as z:
 assert z.testzip() is None
 assert 'frost-skill-preview.html' in z.namelist()
 assert 'xem-thu-gio-bang/app.js' in z.namelist()
 assert '../tong-hop-animation-da-chot-31-10/' not in z.read('xem-thu-gio-bang/app.js').decode()
 assert 'xem-thu-gio-bang/index.html?' in z.read('frost-skill-preview.html').decode()
metadata_path=gallery/'delivery.json'
metadata=json.loads(metadata_path.read_text(encoding='utf-8'))
metadata.update({'zipBytes':animation_zip.stat().st_size,'zipSha256':hashlib.sha256(animation_zip.read_bytes()).hexdigest(),'releaseId':release['id'],'previewPlaybackOverrides':{'hoatinh_skill':release['preview']['hoatinhSkillSpeed']},'previewEffects':{'archerSkill':release['preview']['archerSkill'],'frostSkill':release['preview'].get('frostSkill')},'sourceClipMetadataChanged':False,'unityPlaybackAndWindIntegrated':release.get('runtimePlaybackAndWindIntegrated',False),'allPreviewChangesInUnity':release['latestPreviewChangesIntegratedInUnity']})
metadata_path.write_text(json.dumps(metadata,indent=2),encoding='utf-8')
files=set(root/n for n in ['index.html','tong-hop.css','tong-hop.js','tong-hop-cap-nhat.css','README.md','Mo-bo-tong-hop.cmd','current-release.json','HUONG-DAN-UNITY.md','map-palette.css','xem-3-ky-nang.html'])
for folder in ['ban-do-va-giao-dien/ban-do','giao-dien-lau-dai','thiet-ke-chon-tuong-v1','tong-hop-animation-da-chot-31-10','xem-thu-gio-bang','giao-dien-unity-hien-hanh','am-thanh','mau-map-diu']:
 for p in (root/folder).rglob('*'):
  if not p.is_file():continue
  parts=p.relative_to(root/folder).parts
  if 'assets' in parts or 'maps' in parts:files.add(p)
  elif folder=='giao-dien-lau-dai' and parts[0]=='anh-xem-thu':files.add(p)
  elif folder=='am-thanh' and p.suffix.lower() in ['.wav','.mp3']:files.add(p)
  elif p.suffix.lower() in ['.html','.css','.js','.json','.md','.txt','.cmd'] and p.name not in ['qa.json','browser-review.json','package-checks.json','delivery.json']:files.add(p)
  elif folder=='thiet-ke-chon-tuong-v1' and p.name=='preview-4.png':files.add(p)

# Canonical UI originals shared by the current preview pages.
files.add(root/'ban-do-va-giao-dien/giao-dien/assets/lau-dai-trang-chu.png')
files.add(root/'ban-do-va-giao-dien/giao-dien/assets/logo-ve-binh-co-thach-v1.png')
files.add(root/'ban-do-va-giao-dien/giao-dien/chon-ai/assets/the-gioi-bon-vung.png')
zip_path=root/'VeBinhCoThach-BoThietKe-HienHanh.zip'
with zipfile.ZipFile(zip_path,'w',zipfile.ZIP_DEFLATED,compresslevel=5) as z:
 for p in sorted(files):z.write(p,p.relative_to(root).as_posix())
with zipfile.ZipFile(zip_path) as z:
 assert z.testzip() is None
 assert 'index.html' in z.namelist()
 assert not any(n.endswith('.zip') for n in z.namelist())
 for p in files:assert hashlib.sha256(z.read(p.relative_to(root).as_posix())).digest()==hashlib.sha256(p.read_bytes()).digest(),p
report={'status':'pass','date':release['updated'],'portal':'http://127.0.0.1:8801/index.html','zip':str(zip_path),'bytes':zip_path.stat().st_size,'files':len(files),'sha256':hashlib.sha256(zip_path.read_bytes()).hexdigest(),'zipCRC':'pass','zipFileHashes':'pass','animationRevision':'consolidated-26-10-6.4','sourceClips':52,'unityModified':False,'heroSelectionIntegrated':release['heroSelectionIntegrated'],'uiRevision':release.get('uiRevision'),'preview':json.loads((root/'current-release.json').read_text(encoding='utf-8'))['preview']}
(root.parent/'evidence/DesignCollection/delivery.json').write_text(json.dumps(report,indent=2),encoding='utf-8');print(json.dumps(report))
