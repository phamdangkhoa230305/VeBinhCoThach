"""Deterministic synthesized Foley for Ve Binh Co Thach at 44.1 kHz.
Background music uses the five approved tracks in Audio/Music/Campaign.
"""
from pathlib import Path
import json,wave,hashlib,argparse
import numpy as np
ROOT=Path(__file__).resolve().parents[1]
parser=argparse.ArgumentParser();parser.add_argument('--output',type=Path,default=ROOT/'Unity/VeBinhCoThach/Assets/_Project/Audio');OUT=parser.parse_args().output
SR=44100
rng=np.random.default_rng(1142026)
manifest=[]
def hz(m):return 440*2**((m-69)/12)
def env(t,d,a=.006,r=.08):return np.minimum(1,t/max(a,.0001))*np.minimum(1,(d-t)/max(r,.0001))
def tone(m,d,kind='lute'):
 t=np.arange(round(d*SR))/SR;f=hz(m)
 if kind=='lute':
  y=sum(np.sin(2*np.pi*f*k*t+.06*k)*np.exp(-t*(3.4+.5*k))/k**1.45 for k in range(1,9));y*=env(t,d,.004,.065)
 elif kind=='flute':
  phase=2*np.pi*f*t+.024*np.sin(2*np.pi*5*t);y=(np.sin(phase)+.16*np.sin(phase*2)+.055*np.sin(phase*3))*env(t,d,.075,.13)
 elif kind=='pad':
  y=sum(np.sin(2*np.pi*f*det*t)*amp for det,amp in [(1,.6),(.998,.21),(1.002,.19),(2,.13)]);y*=env(t,d,.36,.45)
 elif kind=='bass':y=(np.sin(2*np.pi*f*t)+.22*np.sin(4*np.pi*f*t))*env(t,d,.018,.14)*np.exp(-t*.35)
 else:y=(np.sin(2*np.pi*f*t)+.25*np.sin(2*np.pi*f*2.003*t)+.1*np.sin(2*np.pi*f*3.98*t))*np.exp(-t*3)*env(t,d,.003,.12)
 return y.astype(np.float32)
def noise(d,lo=0,hi=7000):
 n=round(d*SR);x=rng.standard_normal(n);f=np.fft.rfftfreq(n,1/SR);spec=np.fft.rfft(x);filt=np.exp(-(f/max(hi,1))**4)*(1-np.exp(-(f/max(lo,1))**4) if lo else 1);x=np.fft.irfft(spec*filt,n);x/=max(np.std(x),1e-6);return x.astype(np.float32)
def put(buf,y,start,gain=1,pan=0,wrap=False):
 pos=round(start*SR);stereo=buf.ndim==2;y=np.asarray(y)*gain
 if stereo:
  y=np.column_stack((y*np.sqrt((1-pan)/2),y*np.sqrt((1+pan)/2)))
 if wrap:
  for offset in range(0,len(y),len(buf)):
   block=y[offset:offset+len(buf)];idx=(np.arange(len(block))+pos+offset)%len(buf);buf[idx]+=block
 else:
  end=min(len(buf),pos+len(y));src=max(0,-pos);pos=max(0,pos)
  if end>pos:buf[pos:end]+=y[src:src+end-pos]
def room(x,loop=False):
 y=x.copy()
 for i,(delay,amp) in enumerate([(.071,.16),(.139,.10),(.227,.075),(.359,.05)]):
  n=round(delay*SR);shift=np.roll(x,n,axis=0)
  if not loop:shift[:n]=0
  if x.ndim==2 and i%2:shift=shift[:,::-1]
  y+=shift*amp
 return y
def save(name,x,folder,loop=False,peak=.68):
 x=np.nan_to_num(x);x=x-np.mean(x,axis=0);x=np.tanh(x*.8)
 x*=peak/max(float(np.max(np.abs(x))),1e-8)
 if not loop:
  ramp=np.ones(len(x));n=min(round(.004*SR),len(x)//4);r=min(round(.025*SR),len(x)//4);ramp[:n]=np.linspace(0,1,n);ramp[-r:]=np.linspace(1,0,r);x*=ramp[:,None] if x.ndim==2 else ramp
 path=OUT/folder/(name+'.wav');path.parent.mkdir(parents=True,exist_ok=True)
 pcm=np.round(x*32767).astype('<i2')
 with wave.open(str(path),'wb') as w:w.setnchannels(2 if x.ndim==2 else 1);w.setsampwidth(2);w.setframerate(SR);w.writeframes(pcm.tobytes())
 manifest.append({'name':name,'file':path.relative_to(OUT).as_posix(),'seconds':len(x)/SR,'channels':2 if x.ndim==2 else 1,'sampleRate':SR,'loop':loop,'peak':float(np.max(np.abs(x))),'rms':float(np.sqrt(np.mean(x*x))),'loopBoundaryDelta':float(np.max(np.abs(x[-1]-x[0]))) if loop else None,'sha256':hashlib.sha256(path.read_bytes()).hexdigest()})
 return x

# Keep the approved Foley noise stream byte-identical after removing legacy scores.
# Their percussion consumed this many standard-normal samples before the first effect.
rng.standard_normal(16*(3*round(.24*SR)+2*round(.18*SR)+8*round(.08*SR)))
# All effects are newly synthesized Foley; noise is band-limited and fades to zero.
durations={'UiClick':.12,'UiDeny':.22,'UiBack':.18,'Build':.36,'Upgrade':.8,'Sell':.45,'ArrowShot':.25,'ArrowHit':.18,'ArcherSkill':1.10,'FireShot':.38,'FireCharge':1.05,'FireHit':.70,'FrostShot':.32,'FrostHit':.34,'FrostSkill':2.65,'LightningShot':.20,'LightningHit':.24,'LightningCharge':1.0,'LightningBolt':.65,'EnemyDeath':.30,'BossArrival':1.8,'BossDeath':1.4,'CastleHit':.65,'WaveStart':.8,'Meteor':1.08,'MeteorHit':1.05,'Wind':1.8,'Barrier':1.1,'BarrierBlock':.45,'Victory':3.4,'Defeat':2.8}
for cue,d in durations.items():
 t=np.arange(round(d*SR))/SR;x=np.zeros(len(t),np.float32)
 if cue in ['UiClick','UiBack','UiDeny']:
  f={'UiClick':740,'UiBack':480,'UiDeny':210}[cue];x=(np.sin(2*np.pi*(f*t-(90 if cue!='UiClick' else -40)*t*t))*.4+noise(d,800,5000)*.12)*np.exp(-t*(35 if cue=='UiClick' else 22))
 elif cue in ['Upgrade','Sell','Victory','Defeat','WaveStart']:
  notes={'Upgrade':[74,77,81,86],'Sell':[81,77,74],'Victory':[62,65,69,74,77,81,86],'Defeat':[62,60,57,53,50],'WaveStart':[62,69]}[cue]
  step={'Upgrade':.13,'Sell':.08,'Victory':.29,'Defeat':.36,'WaveStart':.23}[cue]
  for i,n in enumerate(notes):put(x,tone(n,max(.15,d-i*step),'bell' if cue in ['Upgrade','Sell'] else 'flute'),i*step,.22)
  if cue=='Victory':
   for n in [62,65,69,74]:put(x,tone(n,2.4,'pad'),.65,.10)
  if cue=='Defeat':put(x,tone(38,d,'bass'),0,.15)
 elif cue in ['ArrowShot','ArcherSkill','Wind','Meteor','FireShot','FrostSkill']:
  rise={'ArrowShot':.02,'ArcherSkill':.25,'Wind':.45,'Meteor':.65,'FireShot':.05,'FrostSkill':.55}[cue];sw=np.exp(-((t-rise)/max(d*.34,.06))**2)*env(t,d,.01,.1);x=noise(d,500 if cue=='ArrowShot' else 120,6000 if cue!='FrostSkill' else 11000)*sw*.25
  if cue=='ArrowShot':x+=np.sin(2*np.pi*210*t)*np.exp(-t*45)*.35
  if cue=='ArcherSkill':
   for i,n in enumerate([74,81,86]):put(x,tone(n,.5,'flute'),i*.16,.11)
  if cue=='Meteor':x+=np.sin(2*np.pi*(120*t+370*t*t))*env(t,d,.15,.08)*.12
  if cue=='FrostSkill':
   for i,n in enumerate([86,81,89,93,98]):put(x,tone(n,1.1,'bell'),.4+i*.28,.09)
 elif cue in ['FireCharge','LightningCharge']:
  x=(noise(d,60,2800)*.16+np.sin(2*np.pi*(90*t+130*t*t))*.13)*env(t,d,.23,.13)*(t/d)**.7
  if cue=='LightningCharge':x+=noise(d,3000,13000)*np.maximum(0,np.sin(2*np.pi*31*t))**14*.10*env(t,d,.16,.1)
 elif cue in ['ArrowHit','Build','CastleHit','FireHit','MeteorHit','BossDeath','EnemyDeath']:
  low={'ArrowHit':280,'Build':105,'CastleHit':64,'FireHit':54,'MeteorHit':39,'BossDeath':48,'EnemyDeath':150}[cue];fall={'ArrowHit':34,'Build':19,'CastleHit':10,'FireHit':9,'MeteorHit':6,'BossDeath':5,'EnemyDeath':22}[cue]
  x=np.sin(2*np.pi*(low*t+45*.025*(1-np.exp(-t/.025))))*np.exp(-t*fall)*.34+noise(d,20,5500)*np.exp(-t*fall*1.8)*.25
  if cue in ['FireHit','MeteorHit','BossDeath']:x+=noise(d,1500,8000)*np.exp(-t*8)*.12
 elif cue in ['FrostShot','FrostHit','Barrier','BarrierBlock']:
  for i,n in enumerate([86,93,98] if cue!='Barrier' else [62,69,74,81]):put(x,tone(n,max(.08,d-i*.018),'bell'),i*.018,.14/(1+i*.3))
  x+=noise(d,2000,14000)*np.exp(-t*25)*.08
 elif cue in ['LightningShot','LightningHit','LightningBolt']:
  x=noise(d,1800,15000)*np.exp(-t*22)*.35*(.4+.6*np.maximum(0,np.sin(t*610)))+noise(d,0,300)*np.exp(-t*6)*.2
 elif cue=='BossArrival':
  for n in [38,45,50]:put(x,tone(n,d,'pad'),0,.19)
  x+=noise(d,0,800)*env(t,d,.45,.6)*.1
 else:raise ValueError(cue)
 import re
 name=re.sub(r'(?<!^)([A-Z])',r'-\1',cue).lower();save(name,room(x),'Sfx',False,.68)
manifest_path=OUT/'audio-assets.json';manifest_path.write_text(json.dumps({'creator':'Original deterministic synthesized Foley generated in-project; no external samples','source':'tools/generate_game_audio.py','seed':1142026,'sampleRate':SR,'musicNote':'Background music uses the five approved tracks in Music/Campaign; this manifest covers effects only','musicLoops':[],'assets':manifest},indent=2),encoding='utf-8')
assert len(manifest)==31
assert all(m['rms']>.005 and m['peak']<=.681 for m in manifest)
print(json.dumps({'assets':len(manifest),'effects':31,'sourceBytes':sum((OUT/m['file']).stat().st_size for m in manifest)}))
