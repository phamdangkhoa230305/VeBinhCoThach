"""Split raw/<writer>/<session>/<label>/*.png by session; never split variants."""
import argparse, json, random
from pathlib import Path

LABELS=['meteor','wind','barrier','invalid']
def main():
    parser=argparse.ArgumentParser();parser.add_argument('--seed',type=int,default=42)
    args=parser.parse_args();root=Path(__file__).resolve().parents[2]
    raw=root/'ml/data/raw';groups={}
    for image in sorted(raw.glob('*/*/*/*.png')):
        writer,session,label,_=image.relative_to(raw).parts
        if label not in LABELS:raise ValueError('Unexpected label: '+label)
        groups.setdefault(writer+'/'+session,[]).append({'path':image.relative_to(root).as_posix(),'label':label,'group':writer+'/'+session})
    if len(groups)<3:raise SystemExit('Collect at least three distinct writer/session groups before splitting. No synthetic dataset is created.')
    keys=sorted(groups);random.Random(args.seed).shuffle(keys)
    test_count=max(1,round(len(keys)*.15));val_count=max(1,round(len(keys)*.15))
    selections={'test':keys[:test_count],'validation':keys[test_count:test_count+val_count],'train':keys[test_count+val_count:]}
    output=root/'ml/data/splits';output.mkdir(parents=True,exist_ok=True)
    for split,selected in selections.items():
        rows=[r for g in selected for r in groups[g]]
        counts={label:sum(r['label']==label for r in rows) for label in LABELS}
        if not rows or min(counts.values())==0:raise SystemExit(f'{split} does not contain all four labels. Collect balanced sessions; existing split files have not been updated.')
    for split,selected in selections.items():
        rows=[r for g in selected for r in groups[g]]
        (output/(split+'.json')).write_text(json.dumps(rows,indent=2),encoding='utf-8')
    (output/'split-info.json').write_text(json.dumps({'seed':args.seed,'groups':selections,'labels':LABELS},indent=2),encoding='utf-8')
    print({name:sum(len(groups[g]) for g in selection) for name,selection in selections.items()})
if __name__=='__main__':main()
