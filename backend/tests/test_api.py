from io import BytesIO
from uuid import uuid4
import numpy as np
from PIL import Image, ImageDraw
from fastapi.testclient import TestClient
from app.main import create_app
from app.preprocessing import preprocess_png

TOKEN={'Authorization':'Bearer '+'a'*64}

def test_model_is_explicitly_unavailable(tmp_path):
    with TestClient(create_app(str(tmp_path/'db'),str(tmp_path/'models'))) as client:
        assert client.get('/health').json()['modelReady'] is False
        assert client.get('/ready').status_code==503
        assert client.post('/predict',params={'request_id':str(uuid4())},files={'image':('x.png',b'not png','image/png')}).status_code==503

def test_progress_roundtrip_idempotency_and_conflict(tmp_path):
    database=str(tmp_path/'db')
    with TestClient(create_app(database,str(tmp_path/'models'))) as client:
        assert client.get('/progress').status_code==401
        assert client.get('/progress',headers=TOKEN).json()['unlockedHeroes']==['archer']
        payload={'requestId':str(uuid4()),'expectedRevision':0,'completedLevels':['forest']}
        saved=client.put('/progress',headers=TOKEN,json=payload)
        assert saved.status_code==200
        assert saved.json()['unlockedHeroes']==['archer','cannon']
        assert client.put('/progress',headers=TOKEN,json=payload).json()==saved.json()
        assert client.put('/progress',headers=TOKEN,json={**payload,'completedLevels':['forest','ice']}).status_code==409
        assert client.put('/progress',headers=TOKEN,json={**payload,'requestId':str(uuid4())}).status_code==409
        assert client.get('/progress',headers={'Authorization':'Bearer '+'b'*64}).json()['revision']==0
        assert client.put('/progress',headers=TOKEN,json={'requestId':str(uuid4()),'expectedRevision':1,'completedLevels':['ice']}).status_code==422
    with TestClient(create_app(database,str(tmp_path/'models'))) as restarted:
        assert restarted.get('/progress',headers=TOKEN).json()==saved.json()
        assert restarted.put('/progress',headers=TOKEN,json={'requestId':str(uuid4()),'expectedRevision':1,'completedLevels':[]}).status_code==409

def test_preprocessing_shared_contract():
    image=Image.new('RGBA',(200,100),'white')
    ImageDraw.Draw(image).line([(50,70),(100,15),(150,70),(50,70)],fill='black',width=7)
    data=BytesIO();image.save(data,format='PNG')
    result=preprocess_png(data.getvalue())
    assert result.shape==(64,64,1)
    assert result.dtype==np.float32 and 0<=result.min()<=result.max()<=1
    assert result.max()>.9

def test_empty_and_non_image_rejected():
    import pytest
    blank=BytesIO();Image.new('RGB',(64,64),'white').save(blank,format='PNG')
    for content in [blank.getvalue(),b'broken']:
        with pytest.raises(ValueError):preprocess_png(content)
