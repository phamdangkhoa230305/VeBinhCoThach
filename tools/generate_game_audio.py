"""Original score and synthetic Foley for Ve Binh Co Thach. No sampled/licensed audio.
Deterministic seed; source WAVs at 44.1 kHz. Music notes/tails wrap across the loop.
"""
from pathlib import Path
import json,wave,hashlib
import numpy as np
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Unity/VeBinhCoThach/Assets/_Project/Audio'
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

def music(battle):
 tempo=112 if battle else 88;beat=60/tempo;bars=16;duration=bars*4*beat;buf=np.zeros((round(duration*SR),2),np.float32)
 chords=[(50,[0,3,7]),(46,[0,4,7]),(53,[0,4,7]),(48,[0,4,7]),(50,[0,3,7]),(43,[0,3,7]),(46,[0,4,7]),(45,[0,4,7])]
 melody=[[74,77,76,72],[74,77,81,77],[76,77,81,79],[76,72,69,72],[74,77,79,81],[79,77,74,70],[77,74,70,72],[73,76,69,73]]
 for bar in range(bars):
  root,steps=chords[bar%8];start=bar*4*beat
  for j,k in enumerate(steps):put(buf,tone(root+12+k,4.8*beat,'pad'),start,.09 if battle else .10,[-.5,.05,.5][j],True)
  arp=[0,2,1,2,0,1,2,1]
  for i,a in enumerate(arp):put(buf,tone(root+steps[a]+(12 if i%4==3 else 0),.9*beat,'lute'),start+i*.5*beat,.12 if battle else .15,.32*np.sin(i*1.7),True)
  for b in [0,2]:put(buf,tone(root-12,1.7*beat,'bass'),start+b*beat,.16 if battle else .12,0,True)
  for i,note in enumerate(melody[bar%8]):
   if not battle and i==3 and bar%2:continue
   put(buf,tone(note+(12 if bar>=8 and bar%4==2 else 0),(.66 if battle else .88)*beat,'flute'),start+([0,1.4,2.3,3.15][i])*beat,.12 if battle else .135,.12,True)
  if bar%4==3:put(buf,tone(root+24+steps[1],1.5*beat,'bell'),start+3.5*beat,.07,-.35,True)
  if battle:
   for b in [0,2,2.75]:
    d=.24;t=np.arange(round(d*SR))/SR;drum=np.sin(2*np.pi*(58*t+18*.035*(1-np.exp(-t/.035))))*np.exp(-t*17)+noise(d,0,180)*np.exp(-t*35)*.13;put(buf,drum,start+b*beat,.12,0,True)
   for b in [1,3]:
    d=.18;t=np.arange(round(d*SR))/SR;put(buf,(noise(d,300,8500)*.22+np.sin(2*np.pi*180*t)*.2)*np.exp(-t*28),start+b*beat,.1,-.1,True)
   for b in np.arange(0,4,.5):
    d=.08;t=np.arange(round(d*SR))/SR;put(buf,noise(d,5000,15000)*np.exp(-t*65),start+b*beat,.015,.4,True)
  else:
   for b in [0,2]:
    d=.20;t=np.arange(round(d*SR))/SR;put(buf,np.sin(2*np.pi*100*t)*np.exp(-t*25),start+b*beat,.025,0,True)
 return save('battle-music' if battle else 'menu-music',room(buf,True),'Music',True,.48)

menu=music(False);music(True)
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
manifest_path=OUT/'audio-assets.json';manifest_path.write_text(json.dumps({'creator':'Original deterministic score and synthesized Foley generated in-project; no external samples','source':'tools/generate_game_audio.py','seed':1142026,'sampleRate':SR,'musicStyle':'Fantasy chamber score: plucked strings, flute, pads, bass, bells, light percussion','musicLoops':['menu-music','battle-music'],'assets':manifest},indent=2),encoding='utf-8')
assert len(manifest)==33
assert all(m['rms']>.005 and m['peak']<=.681 for m in manifest)
print(json.dumps({'assets':len(manifest),'musicLoops':2,'effects':31,'sourceBytes':sum((OUT/m['file']).stat().st_size for m in manifest),'maxMusicLoopBoundaryDelta':max(m['loopBoundaryDelta'] for m in manifest if m['loop'])}))
