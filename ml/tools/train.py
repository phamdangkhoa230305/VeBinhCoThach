"""Train only when real grouped dataset manifests exist; no fabricated metrics."""
import argparse,json,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
sys.path.insert(0,str(ROOT/'backend'))
import numpy as np
from app.preprocessing import preprocess_png

LABELS=['meteor','wind','barrier','invalid']
def load(name):
    rows=json.loads((ROOT/'ml/data/splits'/f'{name}.json').read_text(encoding='utf-8'))
    return np.stack([preprocess_png((ROOT/r['path']).read_bytes()) for r in rows]),np.array([LABELS.index(r['label']) for r in rows])

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--epochs',type=int,default=30);parser.add_argument('--version',default='gesture-v1');args=parser.parse_args()
    for name in ['train','validation']:
        if not (ROOT/'ml/data/splits'/f'{name}.json').exists():raise SystemExit('Collect real drawings and run split_dataset.py first.')
    import tensorflow as tf
    tf.keras.utils.set_random_seed(42)
    x,y=load('train');vx,vy=load('validation')
    model=tf.keras.Sequential([
        tf.keras.Input(shape=(64,64,1)),
        tf.keras.layers.RandomTranslation(.08,.08),
        tf.keras.layers.Conv2D(16,3,activation='relu'),tf.keras.layers.MaxPooling2D(),
        tf.keras.layers.Conv2D(32,3,activation='relu'),tf.keras.layers.MaxPooling2D(),
        tf.keras.layers.Conv2D(64,3,activation='relu'),tf.keras.layers.GlobalAveragePooling2D(),
        tf.keras.layers.Dropout(.2),tf.keras.layers.Dense(4,activation='softmax')])
    model.compile(optimizer='adam',loss='sparse_categorical_crossentropy',metrics=['accuracy'])
    output=ROOT/'ml/models';output.mkdir(exist_ok=True)
    history=model.fit(x,y,validation_data=(vx,vy),epochs=args.epochs,batch_size=32,callbacks=[tf.keras.callbacks.EarlyStopping(patience=6,restore_best_weights=True)])
    model.save(output/'gesture.keras')
    metadata={'version':args.version,'labels':LABELS,'inputShape':[64,64,1],'confidenceThreshold':.8,'preprocessing':'dark strokes; white/transparent background; crop/pad; grayscale ink 0..1','thresholdStatus':'initial; tune on validation only'}
    (output/'metadata.json').write_text(json.dumps(metadata,indent=2),encoding='utf-8')
    (ROOT/'ml/reports/training-history.json').write_text(json.dumps(history.history,indent=2),encoding='utf-8')
if __name__=='__main__':main()
