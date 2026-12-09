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


def test_old_clients_cannot_read_or_write_cloud_campaign_progress(tmp_path):
    import sqlite3
    database=str(tmp_path/'db')
    with TestClient(create_app(database,str(tmp_path/'models'))) as client:
        for headers in [{},TOKEN]:
            assert client.get('/progress',headers=headers).status_code==410
            response=client.put('/progress',headers=headers,json={'completedLevels':['forest']})
            assert response.status_code==410
        assert client.get('/cloud/status').json()['progressSyncEnabled'] is False
    with sqlite3.connect(database) as db:
        tables={row[0] for row in db.execute("SELECT name FROM sqlite_master WHERE type='table'")}
    assert 'progress' not in tables and 'requests' not in tables


def test_old_pending_campaign_snapshots_are_not_published(tmp_path):
    import sqlite3
    import json
    from app.adafruit import AdafruitCloud
    database=str(tmp_path/'db')
    with sqlite3.connect(database) as db:
        db.execute('CREATE TABLE cloud_outbox (feed TEXT PRIMARY KEY, value TEXT NOT NULL, queued_at REAL NOT NULL)')
        db.execute('INSERT INTO cloud_outbox VALUES (?,?,?)',('vbc-progress-old',json.dumps({'completedLevels':['forest']}),0))
    with TestClient(create_app(database,str(tmp_path/'models'),AdafruitCloud(),False)) as client:
        assert client.get('/cloud/status').json()['pending']==0
