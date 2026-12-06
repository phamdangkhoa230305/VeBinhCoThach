"""Artifact checks use synthetic APKs; these tests do not claim to build Unity."""
import importlib.util
import json
import zipfile
from pathlib import Path
import pytest

spec=importlib.util.spec_from_file_location('record_build_evidence',Path(__file__).parents[1]/'record_build_evidence.py')
rec=importlib.util.module_from_spec(spec)
spec.loader.exec_module(rec)

@pytest.fixture
def build(tmp_path):
    project=tmp_path/'Unity/VeBinhCoThach'
    for folder in ('Assets','Packages','ProjectSettings'):
        (project/folder).mkdir(parents=True)
    (project/'Assets/source.cs').write_text('current source')
    apk=project/'Builds/Android/VeBinhCoThach-current.apk'
    apk.parent.mkdir(parents=True)
    with zipfile.ZipFile(apk,'w') as z:
        z.writestr('lib/arm64-v8a/libil2cpp.so',b'test fixture only')
        z.writestr('assets/bin/Data/globalgamemanagers',' '.join(rec.SCENES))
    report={'inputFingerprintScheme':rec.FINGERPRINT_SCHEME,'status':'pass','result':'Succeeded','errors':0,'apk':str(apk),
            'sha256':rec.file_hash(apk),'inputSha256':rec.inputs_hash(project),
            'scenes':['Assets/'+s+'.unity' for s in rec.SCENES]}
    marker=tmp_path/'build.json'
    marker.write_text(json.dumps(report))
    return project,apk,marker,report

def test_current_artifact_verifies_with_exact_source_hash(build):
    project,apk,marker,_=build
    result=rec.verify(marker,project)
    assert result['status']=='pass' and result['phoneTested'] is False
    assert result['apk']==str(apk.resolve())

@pytest.mark.parametrize('change',['source','apk','legacy_path','failed_build','scene_list'])
def test_stale_or_incomplete_artifact_is_rejected(build,change):
    project,apk,marker,report=build
    if change=='source': (project/'Assets/source.cs').write_text('new source')
    elif change=='apk': apk.write_bytes(b'overwritten')
    elif change=='legacy_path': report['apk']=str(project.parents[1]/'builds/Android/VeBinhCoThach-current.apk')
    elif change=='failed_build': report['status']='building'
    else: report['scenes'].remove('Assets/HeroSelect.unity')
    marker.write_text(json.dumps(report))
    with pytest.raises(ValueError):rec.verify(marker,project)


def test_campaign_presence_checks_required_assets_instead_of_legacy_root_count(tmp_path):
    spec=importlib.util.spec_from_file_location('check_workspace',Path(__file__).parents[1]/'check_workspace.py')
    workspace=importlib.util.module_from_spec(spec);spec.loader.exec_module(workspace)
    missing=workspace.campaign_presence(tmp_path)['missing']
    for name in missing:
        path=tmp_path/name;path.parent.mkdir(parents=True,exist_ok=True);path.write_text('fixture')
    # Extra/removed legacy root prefabs do not determine the playable campaign.
    for i in range(9):
        (tmp_path/f'Assets/_Project/Prefabs/legacy-{i}.prefab').write_text('fixture')
    assert workspace.campaign_presence(tmp_path)['ok'] is True
    (tmp_path/'Assets/_Project/Prefabs/Gameplay/Selected_hoatinh.prefab').unlink()
    result=workspace.campaign_presence(tmp_path)
    assert not result['ok'] and len(result['missing'])==1


def test_input_fingerprint_matches_csharp_ordinal_order_on_windows(tmp_path):
    import hashlib
    for name, value in [('Assets/a.asset', b'lower'), ('Assets/B.asset', b'upper'), ('Packages/manifest.json', b'package')]:
        path=tmp_path/name;path.parent.mkdir(parents=True,exist_ok=True);path.write_bytes(value)
    expected=hashlib.sha256()
    for name in ['Assets/B.asset','Assets/a.asset','Packages/manifest.json']:
        expected.update(name.encode())
        expected.update(hashlib.sha256((tmp_path/name).read_bytes()).hexdigest().encode())
    assert rec.inputs_hash(tmp_path)==expected.hexdigest()


def test_generated_xr_caches_do_not_invalidate_authored_source_fingerprint(build):
    project,apk,marker,report=build
    settings=project/'ProjectSettings/ProjectSettings.asset'
    library=project/'Assets/_Project/ScriptableObjects/RelicMarkerLibrary.asset'
    library.parent.mkdir(parents=True,exist_ok=True)
    settings.write_text('Settings:\n  preloadedAssets: []\n  productName: Original\n')
    library.write_text('Library:\n  m_DataStore:\n    m_Storage: []\n  m_Images: authored-marker\n')
    report['inputSha256']=rec.inputs_hash(project);marker.write_text(json.dumps(report))
    guid=sorted(rec.GENERATED_PRELOADS)[0]
    settings.write_text('Settings:\n  preloadedAssets:\n  - {fileID: 1, guid: '+guid+', type: 2}\n  productName: Original\n')
    library.write_text('Library:\n  m_DataStore:\n    m_Storage:\n    - key: com.unity.xr.arcore\n      value: generated-platform-bytes\n  m_Images: authored-marker\n')
    assert rec.verify(marker,project)['status']=='pass'
    library.write_text(library.read_text().replace('authored-marker','different-marker'))
    with pytest.raises(ValueError):rec.verify(marker,project)


def test_manual_preloaded_assets_are_still_protected_by_fingerprint(build):
    project,_,marker,report=build
    settings=project/'ProjectSettings/ProjectSettings.asset'
    settings.write_text('Settings:\n  preloadedAssets: []\n')
    report['inputSha256']=rec.inputs_hash(project);marker.write_text(json.dumps(report))
    settings.write_text('Settings:\n  preloadedAssets:\n  - {fileID: 1, guid: '+('f'*32)+', type: 2}\n')
    with pytest.raises(ValueError):rec.verify(marker,project)
