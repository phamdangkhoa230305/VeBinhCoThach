using System.Collections.Generic;
using UnityEngine;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Gameplay
{
    /// <summary>One overhead cloud and a single fan of target-locked lightning ribbons.</summary>
    [DisallowMultipleComponent]
    public sealed class LightningBranchEffect : MonoBehaviour
    {
        public const int SkillDamageMultiplier=2;
        private sealed class Layer
        {
            public readonly Mesh Mesh;
            public readonly MeshRenderer Renderer;
            private readonly List<Vector3> _vertices=new List<Vector3>(8192);
            private readonly List<Color> _colors=new List<Color>(8192);
            private readonly List<int> _indices=new List<int>(16384);
            public Layer(Transform root,string name,Material material,int order)
            {
                var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(root,false);
                Mesh=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};Mesh.MarkDynamic();go.GetComponent<MeshFilter>().sharedMesh=Mesh;
                Renderer=go.GetComponent<MeshRenderer>();Renderer.sharedMaterial=material;
                Renderer.sortingLayerName="Effects";Renderer.sortingOrder=order;Renderer.enabled=false;
            }
            public void Clear(){_vertices.Clear();_colors.Clear();_indices.Clear();}
            private void Triangle(Vector3 a,Vector3 b,Vector3 c,Color ca,Color cb,Color cc)
            {
                int n=_vertices.Count;_vertices.Add(a);_vertices.Add(b);_vertices.Add(c);
                _colors.Add(ca);_colors.Add(cb);_colors.Add(cc);_indices.Add(n);_indices.Add(n+1);_indices.Add(n+2);
            }
            public void Ribbon(Vector3 a,Vector3 b,float width,Color color)
            {
                var delta=b-a;if(delta.sqrMagnitude<.000001f)return;
                var side=new Vector3(-delta.y,delta.x).normalized*width*.5f;var edge=color;edge.a=0;
                Triangle(a-side,a,b-side,edge,color,edge);Triangle(a,b,b-side,color,color,edge);
                Triangle(a,a+side,b,color,edge,color);Triangle(a+side,b+side,b,edge,edge,color);
            }
            public void Glow(Vector3 center,float radius,Color color,float squash=1)
            {
                var edge=color;edge.a=0;
                for(int i=0;i<20;i++)
                {
                    float a=i*Mathf.PI*.1f,b=(i+1)*Mathf.PI*.1f;
                    Triangle(center,center+new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius*squash),
                        center+new Vector3(Mathf.Cos(b)*radius,Mathf.Sin(b)*radius*squash),color,edge,edge);
                }
            }
            public void Upload(){Mesh.Clear();Mesh.SetVertices(_vertices);Mesh.SetColors(_colors);Mesh.SetTriangles(_indices,0);Mesh.RecalculateBounds();Renderer.enabled=_vertices.Count>0;}
        }
        private sealed class Target
        {
            public EnemyAgent Enemy;public int Version;public float Delay;public bool Hit,Cancelled;
            public Vector3 Origin,End,Ground;public readonly Vector3[] Points=new Vector3[13];
        }
        private readonly List<Target> _targets=new List<Target>(12);
        private readonly Layer[] _layers=new Layer[2];
        private readonly SpriteRenderer[] _clouds=new SpriteRenderer[3];
        private DefenderTower _tower;private BattleSession _battle;private GameObject _root;
        private SpriteAnimationPlayer _cloudPlayer;private SpriteClipDefinition _cloudClip;
        private int _targetCount,_damage;private float _duration,_elapsed,_releaseAt=-1,_radius,_cloudDuration;
        private bool _playing;
        private static readonly Color Violet=new Color(.72f,.65f,1);
        private static readonly Color White=new Color(.96f,.94f,1);
        public bool Visible=>_playing&&_root!=null&&_root.activeSelf;
        public bool Released=>_releaseAt>=0;
        public float Elapsed=>_elapsed;
        public float Radius=>_radius;
        public int TargetCount=>_targetCount;
        public int HitCount {get;private set;}
        public int BurstCount {get;private set;}
        public Transform VisualRoot=>_root==null?null:_root.transform;
        public Vector3 CloudPosition=>_tower.transform.position+new Vector3(0,2.9f,0);
        public Vector3 BeamOrigin(int index)=>_targets[index].Origin;
        public Vector3 BeamEnd(int index)=>_targets[index].End;
        public static LightningBranchEffect For(DefenderTower tower,BattleSession battle)
        {
            var effect=tower.GetComponent<LightningBranchEffect>();
            if(effect==null)effect=tower.gameObject.AddComponent<LightningBranchEffect>();
            if(effect._tower==null)effect.Configure(tower,battle);
            return effect;
        }
        private void Configure(DefenderTower tower,BattleSession battle)
        {
            if(battle.Settings.LightningRibbonMaterial==null)throw new System.InvalidOperationException("Missing lightning ribbon material in battle settings.");
            _tower=tower;_battle=battle;_cloudClip=battle.Settings.SelectedAnimations.Clip("lightning_cloud");_cloudDuration=_cloudClip.Duration;
            _root=new GameObject("Loi Van - Phan Nhanh");_root.transform.SetParent(battle.transform,false);
            for(int i=0;i<3;i++)
            {
                var go=new GameObject(i==0?"Overhead storm cloud":"Cloud wisp "+i,typeof(SpriteRenderer));go.transform.SetParent(_root.transform,false);
                var renderer=go.GetComponent<SpriteRenderer>();renderer.sharedMaterial=battle.Settings.SpriteMaterial;
                renderer.sortingLayerName="Effects";renderer.sortingOrder=i==0?5202:5201;_clouds[i]=renderer;
            }
            _cloudPlayer=_clouds[0].gameObject.AddComponent<SpriteAnimationPlayer>();_cloudPlayer.Configure(_clouds[0],_cloudClip);_cloudPlayer.enabled=false;
            _layers[0]=new Layer(_root.transform,"Lightning glow batch",battle.Settings.LightningRibbonMaterial,5203);
            _layers[1]=new Layer(_root.transform,"Lightning core batch",battle.Settings.LightningRibbonMaterial,5204);
            _root.SetActive(false);
        }
        public void Begin(float duration)
        {
            _duration=duration;_elapsed=0;_releaseAt=-1;_targetCount=0;HitCount=0;BurstCount=0;
            _radius=_tower.Stats.Range;_playing=true;_root.SetActive(true);_cloudPlayer.Play(_cloudClip);Render();
        }
        public void Release()
        {
            if(!_playing||Released||!_battle.CanSimulate)return;
            _elapsed=_tower.SkillElapsed;_releaseAt=_elapsed;_damage=_tower.Stats.Damage*SkillDamageMultiplier;_radius=_tower.Stats.Range;BurstCount++;
            foreach(var enemy in _battle.Spawner.ActiveEnemies)
            {
                if(!InRange(enemy))continue;
                if(_targetCount==_targets.Count)_targets.Add(new Target());
                var target=_targets[_targetCount++];target.Enemy=enemy;target.Version=enemy.SpawnVersion;target.Hit=target.Cancelled=false;
                target.End=enemy.AimPoint;target.Ground=enemy.transform.position;
            }
            for(int i=0;i<_targetCount;i++)_targets[i].Delay=_targetCount<2?0:.105f*i/(_targetCount-1);
            if(_targetCount>0)GameAudio.Play(SoundCue.LightningBolt);
            Render();
        }
        private bool InRange(EnemyAgent enemy)=>enemy!=null&&enemy.Alive&&(enemy.transform.position-_tower.transform.position).sqrMagnitude<=_radius*_radius;
        private bool Valid(Target target)=>!target.Cancelled&&target.Enemy!=null&&target.Enemy.SpawnVersion==target.Version&&InRange(target.Enemy);
        private void Update()
        {
            if(!_playing||_battle==null)return;
            if(_tower==null||!_tower.IsUsingSkill||_battle.Phase!=BattlePhase.Fighting){Stop();return;}
            if(!_battle.CanSimulate)return;
            _elapsed=_tower.SkillElapsed;
            if(Released)for(int i=0;i<_targetCount;i++)
            {
                var target=_targets[i];if(target.Hit)continue;if(!Valid(target)){target.Cancelled=true;continue;}
                if(_elapsed-_releaseAt<target.Delay+.055f)continue;
                target.End=target.Enemy.AimPoint;target.Ground=target.Enemy.transform.position;
                target.Hit=true;if(target.Enemy.TakeDamage(_damage))HitCount++;
            }
            Render();
        }
        private static Color Alpha(Color color,float alpha){color.a=Mathf.Clamp01(alpha);return color;}
        private void Render()
        {
            _root.transform.position=_tower.transform.position;
            float sourceTime=_duration<=0?0:_elapsed/_duration*_cloudDuration;_cloudPlayer.Seek(sourceTime);
            float envelope=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.1f,.8f,_elapsed))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(_duration-.9f,_duration-.25f,_elapsed)));
            var center=CloudPosition-_root.transform.position;center.x+=Mathf.Sin(_elapsed*2.3f)*.018f;
            for(int i=0;i<3;i++)
            {
                _clouds[i].sprite=_clouds[0].sprite;_clouds[i].color=Alpha(Color.white,envelope*(i==0?1:.23f));
                _clouds[i].transform.localPosition=center+(i==0?Vector3.zero:new Vector3(i==1?-.85f:.85f,.23f));
                _clouds[i].transform.localScale=Vector3.one*(i==0?1.05f:.74f);
            }
            foreach(var layer in _layers)layer.Clear();
            _layers[0].Glow(center+Vector3.down*.18f,.88f,Alpha(Violet,envelope*.13f),.7f);
            if(Released)for(int i=0;i<_targetCount;i++)
            {
                var target=_targets[i];if(target.Cancelled||!target.Hit&&!Valid(target))continue;
                float age=_elapsed-_releaseAt-target.Delay;if(age<0||age>.5f)continue;
                float q=Mathf.Clamp01(age/.5f),power=Mathf.Pow(Mathf.Sin(q*Mathf.PI),.35f);
                if(target.Enemy!=null&&target.Enemy.SpawnVersion==target.Version&&InRange(target.Enemy))
                {target.End=target.Enemy.AimPoint;target.Ground=target.Enemy.transform.position;}
                float side=Mathf.Clamp((target.End.x-CloudPosition.x)/3,-1,1);
                target.Origin=_root.transform.position+center+new Vector3(side*.7f,-.35f,0);
                Vector3 from=target.Origin-_root.transform.position,to=target.End-_root.transform.position;
                Vector3 delta=to-from,normal=new Vector3(-delta.y,delta.x).normalized;
                for(int j=0;j<13;j++)
                {
                    float p=j/12f;
                    float jag=(Mathf.Sin(j*2.31f+i*4.7f)*.12f+Mathf.Sin(j*5.61f+i)*.07f+Mathf.Sin(_elapsed*37+j*1.3f)*.026f)*Mathf.Sin(p*Mathf.PI);
                    target.Points[j]=Vector3.Lerp(from,to,p)+normal*jag;
                    if(j>0)
                    {
                        _layers[0].Ribbon(target.Points[j-1],target.Points[j],.2f,Alpha(Violet,power*.28f));
                        _layers[1].Ribbon(target.Points[j-1],target.Points[j],.065f,Alpha(Violet,power*.94f));
                        _layers[1].Ribbon(target.Points[j-1],target.Points[j],.021f,Alpha(White,power));
                    }
                }
                for(int branch=0;branch<2;branch++)
                {
                    int j=branch==0?4:8;float sign=(i+branch)%2==0?1:-1;
                    var a=target.Points[j];var b=a+delta*.06f+normal*.27f*sign;var c=b+delta*.065f-normal*.11f*sign;
                    _layers[1].Ribbon(a,b,.017f,Alpha(Violet,power*.6f));_layers[1].Ribbon(b,c,.012f,Alpha(Violet,power*.4f));
                }
                _layers[0].Glow(from,.34f,Alpha(White,power*.34f));_layers[0].Glow(to,.65f,Alpha(Violet,power*.3f));
                var ground=target.Ground-_root.transform.position;float radius=.23f+q*.36f;
                for(int j=0;j<16;j++)
                {
                    float a=j*Mathf.PI/8,b=(j+1)*Mathf.PI/8;
                    _layers[1].Ribbon(ground+new Vector3(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius*.32f),ground+new Vector3(Mathf.Cos(b)*radius,Mathf.Sin(b)*radius*.32f),.018f,Alpha(Violet,power*.7f));
                }
            }
            foreach(var layer in _layers)layer.Upload();
        }
        private void Stop()
        {
            _playing=false;if(_root!=null)_root.SetActive(false);
            for(int i=0;i<_targetCount;i++)_targets[i].Enemy=null;
        }
        private void OnDisable(){Stop();}
        private void OnDestroy()
        {foreach(var layer in _layers)if(layer!=null)Destroy(layer.Mesh);if(_root!=null)Destroy(_root);}
    }
}
