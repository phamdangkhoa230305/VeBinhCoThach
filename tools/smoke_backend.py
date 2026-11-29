"""Exercise the actual local Docker API using a disposable random profile."""
import json,secrets,subprocess,time,urllib.request,urllib.error
from pathlib import Path
from uuid import uuid4

root=Path(__file__).resolve().parents[1]
base='http://127.0.0.1:18801'
headers={'Authorization':'Bearer '+secrets.token_hex(32),'Content-Type':'application/json'}
def call(path,method='GET',body=None):
    request=urllib.request.Request(base+path,data=None if body is None else json.dumps(body).encode(),method=method,headers=headers)
    with urllib.request.urlopen(request,timeout=8) as response:return json.load(response)
health=call('/health');assert health['status']=='ok' and health['modelReady'] is False
initial=call('/progress');assert initial['revision']==0
payload={'requestId':str(uuid4()),'expectedRevision':0,'completedLevels':['forest']}
saved=call('/progress','PUT',payload);assert saved['revision']==1
assert call('/progress','PUT',payload)==saved
subprocess.run(['docker','compose','restart','api'],cwd=root,check=True,capture_output=True)
for attempt in range(20):
    try:
        if call('/health')['status']=='ok':break
    except (OSError,urllib.error.URLError):time.sleep(1)
else:raise RuntimeError('API did not restart within the startup deadline.')
assert call('/progress')==saved
result={'status':'pass','scope':'Local Docker API smoke test; disposable synthetic profile, no real gameplay completion','health':health,'idempotentWrite':True,'progressPersistedAfterContainerRestart':True,'endpoint':base,'cloudDeployed':False}
(root/'evidence/Setup/docker-api-smoke.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(result))
