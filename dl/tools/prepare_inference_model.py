"""Install the approved Kaggle model with unchanged weights for local Keras 3.12.

Only two forward-version default config fields are removed. No retraining,
threshold tuning, layer replacement or archive Python execution is performed.
"""
import argparse,hashlib,json,zipfile
from pathlib import Path

def sha(data):return hashlib.sha256(data).hexdigest()
def prepare(source:Path,destination:Path,backend_preprocessing:Path):
    metadata=json.loads((source/'metadata.json').read_text(encoding='utf-8'))
    original=(source/'gesture.keras').read_bytes()
    if metadata['labels']!=['meteor','wind','barrier'] or not metadata['finalTestExecuted']:
        raise ValueError('Use the approved final three-class model.')
    if sha(backend_preprocessing.read_bytes())!=metadata['preprocessingSha256']:
        raise ValueError('Preprocessing mismatch.')
    allowed={'InputLayer','RandomFlip','RandomRotation','RandomTranslation','RandomZoom','Conv2D','MaxPooling2D','Flatten','Dense','Dropout'}
    from io import BytesIO
    destination.mkdir(parents=True,exist_ok=True)
    model_path=destination/'gesture.keras'
    removed=[]
    with zipfile.ZipFile(BytesIO(original)) as z:
        config=json.loads(z.read('config.json'))
        if config['class_name']!='Sequential':raise ValueError('Unexpected model class.')
        for layer in config['config']['layers']:
            if layer['class_name'] not in allowed or layer['module']!='keras.layers':raise ValueError('Unexpected layer.')
            params=layer['config']
            if layer['class_name']=='InputLayer' and params.get('optional') is False:
                del params['optional'];removed.append(layer['class_name']+'.optional=False')
            if params.get('quantization_config','absent') is None:
                del params['quantization_config'];removed.append(layer['class_name']+'.quantization_config=None')
        with zipfile.ZipFile(model_path,'w') as result:
            for name in z.namelist():result.writestr(name,json.dumps(config).encode() if name=='config.json' else z.read(name))
        with zipfile.ZipFile(model_path) as result:
            assert result.read('model.weights.h5')==z.read('model.weights.h5')
    metadata.update(modelSha256=sha(model_path.read_bytes()),sourceModelSha256=sha(original),
                    inferenceCompatibility={'removedDefaultFields':removed,'weightsUnchanged':True,'retrained':False})
    import tensorflow as tf
    model=tf.keras.models.load_model(model_path,compile=False,safe_mode=True)
    if model.input_shape!=(None,64,64,1) or model.output_shape!=(None,3):raise ValueError('Unexpected model dimensions.')
    (destination/'metadata.json').write_text(json.dumps(metadata,ensure_ascii=False,indent=2),encoding='utf-8')
    return {'sourceModelSha256':sha(original),'runtimeModelSha256':metadata['modelSha256'],
            'weightsUnchanged':True,'removedDefaultFields':removed,'tensorflow':tf.__version__,
            'keras':tf.keras.__version__,'inputShape':list(model.input_shape),'outputShape':list(model.output_shape)}

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--source',type=Path,required=True);p.add_argument('--destination',type=Path,required=True)
    args=p.parse_args();root=Path(__file__).resolve().parents[2]
    print(json.dumps(prepare(args.source,args.destination,root/'backend/app/preprocessing.py')))
