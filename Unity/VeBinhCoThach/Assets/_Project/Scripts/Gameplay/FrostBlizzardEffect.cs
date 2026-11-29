using System.Collections.Generic;
using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    /// <summary>Approved radial blizzard. Three reusable meshes batch ribbons, mist and snow.</summary>
    [DisallowMultipleComponent]
    public sealed class FrostBlizzardEffect:MonoBehaviour
    {
        private sealed class Layer
        {
            public Mesh Mesh;public MeshRenderer Renderer;
            public readonly List<Vector3> Vertices=new List<Vector3>(6144);
            public readonly List<Color> Colors=new List<Color>(6144);
            public readonly List<int> Indices=new List<int>(9216);
            public void Clear(){Vertices.Clear();Colors.Clear();Indices.Clear();}
            public void Triangle(Vector3 a,Vector3 b,Vector3 c,Color ca,Color cb,Color cc)
            {int at=Vertices.Count;Vertices.Add(a);Vertices.Add(b);Vertices.Add(c);Colors.Add(ca);Colors.Add(cb);Colors.Add(cc);Indices.Add(at);Indices.Add(at+1);Indices.Add(at+2);}
            public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color color)
            {Triangle(a,b,c,color,color,color);Triangle(a,c,d,color,color,color);}
            public void Ribbon(Vector3 a, Vector3 b, Vector3 sideA, Vector3 sideB, Color start, Color end)
            {
                int first=Vertices.Count;
                Vertices.Add(a-sideA);Vertices.Add(a);Vertices.Add(a+sideA);
                Vertices.Add(b-sideB);Vertices.Add(b);Vertices.Add(b+sideB);
                Colors.Add(Opacity(start,0));Colors.Add(start);Colors.Add(Opacity(start,0));
                Colors.Add(Opacity(end,0));Colors.Add(end);Colors.Add(Opacity(end,0));
                for(int i=0;i<2;i++)
                {
                    int at=first+i;
                    Indices.Add(at);Indices.Add(at+1);Indices.Add(at+3);
                    Indices.Add(at+1);Indices.Add(at+4);Indices.Add(at+3);
                }
            }
            public void Upload(){Mesh.Clear();Mesh.SetVertices(Vertices);Mesh.SetColors(Colors);Mesh.SetTriangles(Indices,0);Mesh.RecalculateBounds();Renderer.enabled=Vertices.Count>0;}
        }
        [SerializeField]private Material _material;
        public Material EffectMaterial=>_material;
        public void ConfigureMaterial(Material material)=>_material=material;
        private readonly Layer[] _layers=new Layer[3];private DefenderTower _tower;private BattleSession _battle;private SpriteRenderer _body;
        private float _elapsed,_duration,_release=-1,_radius;private bool _playing;
        public float Elapsed=>_elapsed;public float Radius=>_radius;public bool Visible=>_playing;public bool Released=>_release>=0;
        public static FrostBlizzardEffect For(DefenderTower tower,BattleSession battle)
        {
            var effect=tower.GetComponentInChildren<FrostBlizzardEffect>(true);if(effect!=null){if(effect._tower==null)effect.Configure(tower,battle);return effect;}
            throw new System.InvalidOperationException("The selected Frost prefab must reference the blizzard material.");
        }
        private void Configure(DefenderTower tower,BattleSession battle)
        {
            if(_material==null)throw new System.InvalidOperationException("Missing blizzard material.");_tower=tower;_battle=battle;_body=tower.GetComponent<BattleActorView>().Renderer;
            for(int i=0;i<3;i++){var go=new GameObject(i==0?"Ground frost":i==1?"Wind behind":"Wind in front",typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(transform,false);var layer=new Layer{Mesh=new Mesh{name="Blizzard batch "+i},Renderer=go.GetComponent<MeshRenderer>()};layer.Mesh.MarkDynamic();go.GetComponent<MeshFilter>().sharedMesh=layer.Mesh;layer.Renderer.sharedMaterial=_material;layer.Renderer.sortingLayerID=_body.sortingLayerID;layer.Renderer.enabled=false;_layers[i]=layer;}
        }
        public void Begin(float duration){_duration=duration;_elapsed=0;_release=-1;_radius=_tower.Stats.Range;_playing=true;Render();}
        public void Release(float radius){_radius=radius;_release=_elapsed;Render();}
        private static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        private static Color Ice(float a)=>new Color(.71f,.93f,1,a);
        private static Color Opacity(Color color,float alpha){color.a=alpha;return color;}
        private static Vector3 Polar(float angle,float radius,float squash=1,float height=0)
            =>new Vector3(Mathf.Cos(angle)*radius,Mathf.Sin(angle)*radius*squash+height);
        private static Vector3 Perpendicular(Vector3 direction)=>new Vector3(-direction.y,direction.x).normalized;
        private static float Random01(int n)=>Mathf.Repeat(Mathf.Sin(n*127.17f+9.13f)*43758.54f,1);
        private void Update()
        {
            if(!_playing||_battle==null)return;
            if(_battle.Phase!=BattlePhase.Fighting){Stop();return;}if(_battle.Paused)return;
            _elapsed+=Time.deltaTime;if(_elapsed>=_duration){Stop();return;}Render();
        }
        private void Stop(){_playing=false;foreach(var layer in _layers)if(layer!=null)layer.Renderer.enabled=false;}
        private static void Strip(Layer layer,Vector3 a,Vector3 b,float width,Color color)
        {Vector3 tangent=b-a;if(tangent.sqrMagnitude<.000001f)return;var normal=new Vector3(-tangent.y,tangent.x,0).normalized*width*.5f;layer.Quad(a-normal,a+normal,b+normal,b-normal,color);}
        private void Wave(float radius,float alpha,float width,float time)
        {
            const int steps=80;
            var mist=new Color(.33f,.75f,1,alpha);
            for(int i=0;i<steps;i++)
            {
                float a=i*Mathf.PI*2/steps,b=(i+1)*Mathf.PI*2/steps;
                float start=.47f+.53f*Mathf.Pow(.5f+.5f*Mathf.Cos(a*3-time*5),2);
                float end=.47f+.53f*Mathf.Pow(.5f+.5f*Mathf.Cos(b*3-time*5),2);
                _layers[0].Ribbon(Polar(a,radius),Polar(b,radius),Polar(a,width),Polar(b,width),
                    Opacity(mist,alpha*start),Opacity(mist,alpha*end));
            }
        }

        private static void Mist(Layer layer,Vector3 center,float width,float height,Color color)
        {
            const int steps=14;
            Color edge=Opacity(color,0);
            for(int i=0;i<steps;i++)
            {
                float a=i*Mathf.PI*2/steps,b=(i+1)*Mathf.PI*2/steps;
                layer.Triangle(center,center+Polar(a,width,height/width),center+Polar(b,width,height/width),
                    color,edge,edge);
            }
        }

        private Vector3 WindPoint(float q,float head,float span,float band,float lift,float time)
        {
            float angle=head-(1-q)*span;
            float r=_radius*(band+.14f*q+.028f*Mathf.Sin(2.4f*angle+time*2.8f));
            return Polar(angle,r,.78f,lift+.18f*Mathf.Sin(angle*1.8f+time*1.6f));
        }
        private Vector3 WindNormal(float q,float head,float span,float band,float lift,float time)
            =>Perpendicular(WindPoint(q+.014f,head,span,band,lift,time)-WindPoint(q-.014f,head,span,band,lift,time));

        private void DrawWind(int ribbon,float time,float power)
        {
            const int segments=36;
            float head=time*(2.15f-ribbon*.095f)+ribbon*2.39996f;
            float span=1.55f+.15f*(ribbon%4);
            float band=.27f+.083f*ribbon;
            float lift=.22f+.13f*(ribbon%4);
            for(int j=0;j<segments;j++)
            {
                float q=(float)j/segments,next=(float)(j+1)/segments;
                Vector3 a=WindPoint(q,head,span,band,lift,time),b=WindPoint(next,head,span,band,lift,time);
                Vector3 sideA=WindNormal(q,head,span,band,lift,time);
                Vector3 sideB=WindNormal(next,head,span,band,lift,time);
                float start=Mathf.Pow(Mathf.Max(0,Mathf.Sin(q*Mathf.PI)),1.35f);
                float end=Mathf.Pow(Mathf.Max(0,Mathf.Sin(next*Mathf.PI)),1.35f);
                float alpha=power*(.43f+.07f*(ribbon%3));
                Layer layer=_layers[Mathf.Sin(head-(1-(q+next)*.5f)*span)>=0?1:2];
                layer.Ribbon(a,b,sideA*(.06f+.39f*start),sideB*(.06f+.39f*end),
                    new Color(.16f,.60f,.93f,alpha*start*.76f),new Color(.16f,.60f,.93f,alpha*end*.76f));
                layer.Ribbon(a+sideA*.045f,b+sideB*.045f,sideA*(.018f+.10f*start),sideB*(.018f+.10f*end),
                    Ice(alpha*start),Ice(alpha*end));
                layer.Ribbon(a-sideA*.11f,b-sideB*.11f,sideA*.036f,sideB*.036f,
                    Ice(alpha*start*.22f),Ice(alpha*end*.22f));
            }
        }

        private static void Snowflake(Layer layer,Vector3 p,float size,float angle,float alpha)
        {
            var color=Ice(alpha);
            for(int arm=0;arm<6;arm++)
            {
                float a=angle+arm*Mathf.PI/3;
                Vector3 branch=p+Polar(a,size*.62f);
                Strip(layer,p,p+Polar(a,size),size*.13f,color);
                Strip(layer,branch,branch+Polar(a+.88f,size*.34f),size*.10f,color);
                Strip(layer,branch,branch+Polar(a-.88f,size*.34f),size*.10f,color);
            }
        }
        private void Render()
        {
            foreach(var layer in _layers)layer.Clear();_layers[0].Renderer.sortingOrder=_body.sortingOrder-2000;_layers[1].Renderer.sortingOrder=_body.sortingOrder-1;_layers[2].Renderer.sortingOrder=_body.sortingOrder+1;
            if(_release<0)
            {
                float charge=Ease(0,Mathf.Min(1.4f,_duration*.3f),_elapsed);
                Wave(.45f+charge*.2f,charge*.36f,.085f,_elapsed);
                Mist(_layers[0],Vector3.zero,.95f,.63f,new Color(.17f,.58f,.86f,.28f*charge));
                for(int i=0;i<18;i++)
                {
                    float phase=Mathf.Repeat(_elapsed*.95f+i/18f,1);
                    float a=i*2.39996f+_elapsed*2.4f;
                    Spark(_layers[Mathf.Sin(a)>=0?1:2],Polar(a,.73f-phase*.34f,.55f,.24f+phase*.7f),
                        .023f+phase*.027f,charge*Mathf.Sin(phase*Mathf.PI)*.6f);
                }
            }
            else
            {
                float t=_elapsed-_release,power=Ease(0,.38f,t)*(1-Ease(_duration-.85f,_duration,_elapsed));
                float wave=Mathf.Clamp01(t/.65f);
                if(wave<1)Wave(_radius*wave,Mathf.Sin(wave*Mathf.PI)*.64f,.12f+.18f*wave,t);
                Mist(_layers[0],Vector3.zero,_radius,_radius,new Color(.19f,.50f,.70f,.23f*power));
                for(int i=0;i<17;i++)
                {
                    float a=i*2.39996f+t*(.57f+Random01(i)*.25f);
                    float phase=Mathf.Repeat(t*.47f+Random01(i+36),1);
                    Vector3 p=Polar(a,_radius*(.32f+Random01(i+61)*.49f),.82f,phase*.56f);
                    Mist(_layers[0],p,.82f+phase*.91f,.42f+phase*.58f,
                        new Color(.35f,.69f,.86f,Mathf.Sin(phase*Mathf.PI)*power*.16f));
                }
                for(int i=0;i<9;i++)DrawWind(i,t,power);
                for(int i=0;i<94;i++)
                {
                    float r=_radius*Mathf.Sqrt(Random01(i+23))*.98f;
                    float a=i*2.39996f+t*(1.7f-.8f*r/_radius);
                    float phase=Mathf.Repeat(t*(.35f+Random01(i+79)*.33f)+Random01(i+80),1);
                    float alpha=power*Mathf.Sin(phase*Mathf.PI)*(.39f+Random01(i)*.49f);
                    Vector3 p=Polar(a,r,.92f,phase*1.2f);
                    var layer=_layers[Mathf.Sin(a)>=0?1:2];
                    if(i%7==0)Snowflake(layer,p,.075f+Random01(i+6)*.061f,a*.38f,Mathf.Min(1,alpha*1.18f));
                    else if(i%3==0)Strip(layer,p,p+Polar(a+Mathf.PI/2,.073f+Random01(i+1)*.08f),.014f,Ice(alpha*.68f));
                    else Spark(layer,p,.014f+Random01(i+3)*.023f,alpha);
                }
            }
            foreach(var layer in _layers)layer.Upload();
        }
        private static void Spark(Layer layer,Vector3 p,float size,float alpha)
        {layer.Quad(p+Vector3.up*size,p+Vector3.right*size*.6f,p-Vector3.up*size,p-Vector3.right*size*.6f,Ice(alpha));}
        private void OnDestroy(){foreach(var layer in _layers)if(layer!=null&&layer.Mesh!=null)Destroy(layer.Mesh);}
    }
}
