import hashlib
import json
import logging
import math
import os
import re
import sqlite3
import threading
from contextlib import asynccontextmanager
from pathlib import Path
from typing import Literal
from uuid import UUID

import numpy as np
from fastapi import FastAPI, File, Header, HTTPException, UploadFile
from pydantic import BaseModel, ConfigDict, Field, field_validator
from .preprocessing import preprocess_png

VERSION = '0.2.0-gesture-three-class'
LABELS = ['meteor', 'wind', 'barrier']
LEVELS = ['forest', 'ice', 'swamp', 'fortress']
HEROES = ['archer', 'cannon', 'frost', 'lightning']
RELICS = ['forest-wind-seal', 'siege-ember-core', 'frost-blossom', 'thunder-citadel-heart']
log = logging.getLogger('uvicorn.error')

class ProgressWrite(BaseModel):
    model_config = ConfigDict(extra='forbid')
    requestId: UUID
    expectedRevision: int = Field(ge=0)
    completedLevels: list[Literal['forest', 'ice', 'swamp', 'fortress']] = Field(default_factory=list, max_length=4)

    @field_validator('completedLevels')
    @classmethod
    def sequential(cls, value):
        if value != LEVELS[:len(value)]:
            raise ValueError('Completed levels must be a unique sequential prefix of the campaign.')
        return value

def create_app(database_path: str | None = None, model_dir: str | None = None) -> FastAPI:
    db_path = Path(database_path or os.getenv('DATA_PATH', 'backend/data/progress.sqlite3'))
    models = Path(model_dir or os.getenv('MODEL_DIR', 'backend/models'))
    lock = threading.Lock()
    state = {'model': None, 'metadata': None, 'error': None}

    def connect():
        db = sqlite3.connect(db_path, timeout=10)
        db.row_factory = sqlite3.Row
        return db

    @asynccontextmanager
    async def lifespan(_):
        db_path.parent.mkdir(parents=True, exist_ok=True)
        with connect() as db:
            db.execute('CREATE TABLE IF NOT EXISTS progress (profile TEXT PRIMARY KEY, revision INTEGER NOT NULL, levels TEXT NOT NULL)')
            db.execute('CREATE TABLE IF NOT EXISTS requests (profile TEXT, request_id TEXT, payload TEXT, response TEXT, PRIMARY KEY(profile,request_id))')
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
        yield

    api = FastAPI(title='Ve Binh Co Thach API', version=VERSION, lifespan=lifespan)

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
        return {'requestId':str(request_id),'label':label,'confidence':confidence,'accepted':accepted,
                'modelVersion':metadata['version'],'confidenceThreshold':threshold}

    def profile(authorization):
        if not authorization or not re.fullmatch(r'Bearer [a-fA-F0-9]{64}', authorization):
            raise HTTPException(401, 'Use a locally generated 32-byte random installation token in Bearer format.')
        return hashlib.sha256(authorization[7:].encode()).hexdigest()

    def response(revision, completed):
        return {'revision':revision,'completedLevels':completed,'unlockedHeroes':HEROES[:min(4,len(completed)+1)],'ownedRelics':RELICS[:len(completed)],'unlockedLevels':LEVELS[:min(4,len(completed)+1)]}

    @api.get('/progress')
    def get_progress(authorization: str | None = Header(default=None)):
        identity = profile(authorization)
        with connect() as db:
            row = db.execute('SELECT * FROM progress WHERE profile=?',(identity,)).fetchone()
        return response(row['revision'], json.loads(row['levels'])) if row else response(0, [])

    @api.put('/progress')
    def put_progress(body: ProgressWrite, authorization: str | None = Header(default=None)):
        identity=profile(authorization); request_id=str(body.requestId)
        payload=json.dumps(body.model_dump(mode='json'),sort_keys=True)
        with connect() as db:
            db.execute('BEGIN IMMEDIATE')
            prior=db.execute('SELECT payload,response FROM requests WHERE profile=? AND request_id=?',(identity,request_id)).fetchone()
            if prior:
                if prior['payload'] != payload:
                    raise HTTPException(409,'This request ID was already used for a different payload.')
                return json.loads(prior['response'])
            old=db.execute('SELECT * FROM progress WHERE profile=?',(identity,)).fetchone()
            revision=old['revision'] if old else 0
            if body.expectedRevision != revision:
                raise HTTPException(409,'Stale revision. Reload progress before saving.')
            previous=json.loads(old['levels']) if old else []
            if body.completedLevels[:len(previous)] != previous:
                raise HTTPException(409,'This update would remove existing campaign progress.')
            result=response(revision+1,body.completedLevels)
            db.execute('INSERT INTO progress VALUES (?,?,?) ON CONFLICT(profile) DO UPDATE SET revision=excluded.revision,levels=excluded.levels',(identity,revision+1,json.dumps(body.completedLevels)))
            db.execute('INSERT INTO requests VALUES (?,?,?,?)',(identity,request_id,payload,json.dumps(result)))
        log.info('progress request_id=%s revision=%s',request_id,result['revision'])
        return result
    return api

app=create_app()
