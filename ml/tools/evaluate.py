import json
from pathlib import Path
import numpy as np
from train import ROOT,LABELS,load

def main():
    import tensorflow as tf
    model_path=ROOT/'ml/models/gesture.keras'
    if not model_path.exists() or not (ROOT/'ml/data/splits/test.json').exists():raise SystemExit('A trained model and independent test split are required.')
    x,y=load('test');model=tf.keras.models.load_model(model_path,compile=False)
    scores=model.predict(x,verbose=0);pred=scores.argmax(axis=1)
    matrix=np.zeros((4,4),dtype=int)
    for actual,guess in zip(y,pred):matrix[actual,guess]+=1
    metrics=[]
    for i,label in enumerate(LABELS):
        tp=int(matrix[i,i]);precision=tp/max(1,int(matrix[:,i].sum()));recall=tp/max(1,int(matrix[i,:].sum()))
        metrics.append({'label':label,'precision':precision,'recall':recall,'f1':2*precision*recall/max(1e-9,precision+recall)})
    threshold=json.loads((ROOT/'ml/models/metadata.json').read_text())['confidenceThreshold']
    invalid=(y==3);accepted=(pred!=3)&(scores.max(axis=1)>=threshold)
    result={'labels':LABELS,'testSamples':len(y),'accuracy':float(np.mean(pred==y)),'macroF1':float(np.mean([m['f1'] for m in metrics])),'confusionMatrix':matrix.tolist(),'perClass':metrics,'invalidFalseAcceptRate':float(np.mean(accepted[invalid])) if invalid.any() else None}
    (ROOT/'ml/reports/test-metrics.json').write_text(json.dumps(result,indent=2),encoding='utf-8');print(json.dumps(result,indent=2))
if __name__=='__main__':main()
