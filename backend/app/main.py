import hashlib
import json
import logging
import math
import os
import sqlite3
import threading
from contextlib import asynccontextmanager
from pathlib import Path
from uuid import UUID

import numpy as np
from fastapi import FastAPI, File, HTTPException, UploadFile
from .preprocessing import preprocess_png
from .adafruit import AdafruitCloud

VERSION = '0.4.0-recognition-only'
LABELS = ['meteor', 'wind', 'barrier']
log = logging.getLogger('uvicorn.error')

def create_app(database_path: str | None = None, model_dir: str | None = None,
               cloud: AdafruitCloud | None = None, cloud_background: bool = True) -> FastAPI:
    db_path = Path(database_path or os.getenv('DATA_PATH', 'backend/data/progress.sqlite3'))
    models = Path(model_dir or os.getenv('MODEL_DIR', 'backend/models'))
    lock = threading.Lock()
    state = {'model': None, 'metadata': None, 'error': None}
    cloud = cloud if cloud is not None else AdafruitCloud.from_env()

    def connect():
        db = sqlite3.connect(db_path, timeout=10)
        db.row_factory = sqlite3.Row
        return db

    @asynccontextmanager
    async def lifespan(_):
        db_path.parent.mkdir(parents=True, exist_ok=True)
        cloud.start(connect, background=cloud_background)
        model_file = models/'gesture.keras'
        metadata_file = models/'metadata.json'
        if model_file.exists() and metadata_file.exists():
            try:
                import tensorflow as tf
                metadata = json.loads(metadata_file.read_text(encoding='utf-8'))
                if metadata['labels'] != LABELS:
                    raise ValueError('Unexpected model label order.')
                threshold = metadata['confidenceThreshold']
                if isinstance(threshold, bool) or not isinstance(threshold, (int, float)) or not math.isfinite(threshold) or not 0 <= threshold <= 1.01:
                    raise ValueError('Invalid confidence threshold.')
                if metadata.get('inputShape') != [64,64,1] or not isinstance(metadata.get('version'), str) or not metadata['version']:
                    raise ValueError('Invalid model metadata.')
                if metadata.get('preprocessingSha256') != hashlib.sha256(Path(__file__).with_name('preprocessing.py').read_bytes()).hexdigest():
                    raise ValueError('Model preprocessing contract differs from the service.')
                if metadata.get('modelSha256') != hashlib.sha256(model_file.read_bytes()).hexdigest():
                    raise ValueError('Model checksum differs from metadata.')
                loaded = tf.keras.models.load_model(model_file, compile=False, safe_mode=True)
                if tuple(loaded.input_shape[1:]) != (64,64,1) or loaded.output_shape[-1] != 3:
                    raise ValueError('Model dimensions do not match the API contract.')
                state['model'] = loaded
                state['metadata'] = metadata
            except Exception as exc:
                state['error'] = type(exc).__name__
                log.error('Model unavailable: %s', type(exc).__name__)
        try:
            yield
        finally:
            cloud.close()

    api = FastAPI(title='Ve Binh Co Thach API', version=VERSION, lifespan=lifespan)

    @api.get('/cloud/status')
    def cloud_status():
        return cloud.status()

    @api.get('/health')
    def health():
        return {'status':'ok','serviceVersion':VERSION,'modelReady':state['model'] is not None,'modelVersion':(state['metadata'] or {}).get('version'),
                'labels':LABELS,'confidenceThreshold':(state['metadata'] or {}).get('confidenceThreshold')}

    @api.get('/ready')
    def ready():
        if state['model'] is None:
            raise HTTPException(503, 'A trained gesture model has not been installed.')
        return {'status':'ready'}

    @api.post('/predict')
    def predict(request_id: UUID, image: UploadFile = File(...)):
        if state['model'] is None:
            raise HTTPException(503, 'A trained gesture model has not been installed. No simulated prediction is returned.')
        content = image.file.read(1_048_577)
        if len(content) > 1_048_576:
            raise HTTPException(413, 'Maximum PNG upload is 1 MiB.')
        try:
            array = preprocess_png(content)
        except ValueError as exc:
            raise HTTPException(422, str(exc)) from exc
        with lock:
            output = np.asarray(state['model'](array[None,...], training=False))
        if (output.shape != (1,3) or not np.all(np.isfinite(output)) or
            np.any(output < 0) or np.any(output > 1) or not np.isclose(output.sum(), 1, atol=.001)):
            raise HTTPException(503, 'Model returned invalid values.')
        scores = output[0]
        index = int(np.argmax(scores)); confidence = float(scores[index])
        metadata = state['metadata']
        label = metadata['labels'][index]
        threshold = float(metadata['confidenceThreshold'])
        accepted = confidence >= threshold
        log.info('predict request_id=%s accepted=%s label=%s', request_id, accepted, label)
        result = {'requestId':str(request_id),'label':label,'confidence':confidence,'accepted':accepted,
                'modelVersion':metadata['version'],'confidenceThreshold':threshold}
        cloud.queue_recognition(result)
        return result

    # Old APKs receive an explicit retirement response; they cannot upload or restore progress.
    @api.api_route('/progress', methods=['GET', 'PUT'], include_in_schema=False)
    def retired_progress():
        raise HTTPException(410, 'Cloud campaign progress has been removed. Progress remains on each device.')

    return api

app=create_app()
