"""Real-model integration tests; explicitly skipped if inference dependencies are absent."""
import importlib.util,json,shutil
from io import BytesIO
from pathlib import Path
from uuid import uuid4
import pytest
from fastapi.testclient import TestClient
from PIL import Image,ImageDraw
from app.main import create_app

MODELS=Path(__file__).resolve().parents[1]/'models'
pytestmark=pytest.mark.skipif(importlib.util.find_spec('tensorflow') is None or not (MODELS/'gesture.keras').exists(),reason='Run with .venv-ml and the installed real model.')

@pytest.fixture(scope='module')
def client(tmp_path_factory):
    with TestClient(create_app(str(tmp_path_factory.mktemp('gesture')/'db'),str(MODELS))) as c:
        assert c.get('/ready').status_code==200
        yield c

def png(symbol):
    image=Image.new('RGB',(512,336),'white');draw=ImageDraw.Draw(image)
    if symbol=='triangle':draw.line([(160,260),(256,70),(352,260),(160,260)],fill='black',width=5)
    elif symbol=='zigzag':draw.line([(160,70),(352,70),(160,168),(352,168),(160,260)],fill='black',width=5)
    elif symbol=='circle':draw.ellipse((171,75,341,245),outline='black',width=5)
    stream=BytesIO();image.save(stream,format='PNG');return stream.getvalue()

@pytest.mark.parametrize('symbol,label',[('triangle','meteor'),('zigzag','wind'),('circle','barrier')])
def test_real_three_class_prediction(client,symbol,label):
    request=str(uuid4());response=client.post('/predict',params={'request_id':request},files={'image':('gesture.png',png(symbol),'image/png')})
    assert response.status_code==200
    body=response.json();assert body['requestId']==request and body['label']==label
    assert body['accepted'] is True and .55<=body['confidence']<=1 and body['confidenceThreshold']==.55
    assert body['modelVersion']=='gesture-quickdraw-zigzag-3class-v1'

def test_health_declares_exact_model_contract(client):
    body=client.get('/health').json()
    assert body['modelReady'] and body['labels']==['meteor','wind','barrier']
    assert body['confidenceThreshold']==.55

def test_empty_broken_and_oversized_inputs(client):
    for data,status in [(png('blank'),422),(b'broken',422),(b'x'*1_048_577,413)]:
        response=client.post('/predict',params={'request_id':str(uuid4())},files={'image':('x.png',data,'image/png')})
        assert response.status_code==status
    assert client.post('/predict',params={'request_id':'not-a-uuid'},files={'image':('x.png',png('circle'),'image/png')}).status_code==422

@pytest.mark.parametrize('change',['labels','hash','threshold'])
def test_bad_model_contract_remains_503(tmp_path,change):
    models=tmp_path/'models';models.mkdir();shutil.copyfile(MODELS/'gesture.keras',models/'gesture.keras')
    meta=json.loads((MODELS/'metadata.json').read_text(encoding='utf-8'))
    if change=='labels':meta['labels'].append('invalid')
    elif change=='hash':meta['modelSha256']='0'*64
    else:meta['confidenceThreshold']=float('nan')
    (models/'metadata.json').write_text(json.dumps(meta),encoding='utf-8')
    with TestClient(create_app(str(tmp_path/'db'),str(models))) as c:
        assert not c.get('/health').json()['modelReady'] and c.get('/ready').status_code==503
        assert c.post('/predict',params={'request_id':str(uuid4())},files={'image':('x.png',png('circle'),'image/png')}).status_code==503
