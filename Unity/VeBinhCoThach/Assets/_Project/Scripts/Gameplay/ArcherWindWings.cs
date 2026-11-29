using UnityEngine;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;
namespace VeBinhCoThach.Gameplay
{
    [DisallowMultipleComponent,RequireComponent(typeof(ArcherTower))]
    public sealed class ArcherWindWings : MonoBehaviour
    {
        [SerializeField] private Sprite _wind;
        private ArcherTower _tower;private BattleActorView _view;private SpriteRenderer _body,_near,_far;
        public const float SizeMultiplier=1.25f;
        public Sprite WindSprite=>_wind;
        public bool Visible=>_near!=null&&_near.enabled;
        public void Configure(Sprite wind)=>_wind=wind;
        private void Awake(){_tower=GetComponent<ArcherTower>();_view=GetComponent<BattleActorView>();_body=GetComponent<ActorVisual>().Renderer;_far=Create("VFX/Wind far");_near=Create("VFX/Wind near");}
        private SpriteRenderer Create(string name)
        {var go=new GameObject(name,typeof(SpriteRenderer));go.transform.SetParent(transform,false);var r=go.GetComponent<SpriteRenderer>();r.sprite=_wind;r.sharedMaterial=_body.sharedMaterial;r.sortingLayerID=_body.sortingLayerID;r.enabled=false;return r;}
        public static float Opacity(float t)=>Ease(.1f,.42f,t)*(1-Ease(1.55f,2.06f,t));
        private static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        private void LateUpdate()
        {
            bool active=_wind!=null&&_tower.IsUsingSkill&&_view.UsesSelectedAnimation;
            if(!active){_near.enabled=_far.enabled=false;return;}
            float t=_tower.SkillElapsed,alpha=Opacity(t);_near.enabled=_far.enabled=alpha>.001f;if(alpha<=.001f)return;
            var clip=_view.SelectedPlayer.Clip;float emitter=EmitterHeight(clip,t),lift=emitter-clip.Emitters[0].y;
            float spread=(.38f+.62f*Ease(.1f,.48f,t))*(1-.26f*Ease(1.52f,2.06f,t));
            Apply(_near,t,alpha,spread,lift,false);Apply(_far,t,alpha,spread,lift,true);
        }
        private static float EmitterHeight(SpriteClipDefinition clip,float time)
        {float elapsed=0;for(int i=0;i<clip.Durations.Length;i++){if(time<elapsed+clip.Durations[i]){int next=Mathf.Min(i+1,clip.Emitters.Length-1);return Mathf.Lerp(clip.Emitters[i].y,clip.Emitters[next].y,(time-elapsed)/clip.Durations[i]);}elapsed+=clip.Durations[i];}return clip.Emitters[clip.Emitters.Length-1].y;}
        private void Apply(SpriteRenderer r,float t,float alpha,float spread,float lift,bool far)
        {
            r.transform.localPosition=new Vector3(-32f/140f,125f/140f+lift,0);
            float ratio=far?166f/192f:1;float gust=Mathf.Sin(t*3.6f+(far?.65f:0));
            r.transform.localScale=new Vector3((far?-.87f:1)*spread*ratio*SizeMultiplier,(.86f+.14f*spread)*ratio*SizeMultiplier,1);
            r.transform.localRotation=Quaternion.Euler(0,0,-((far?.02f:-.06f)+gust*.025f)*Mathf.Rad2Deg);
            r.color=new Color(1,1,1,alpha*(far?.66f:.88f));r.sortingOrder=_body.sortingOrder-(far?2:1);
        }
    }
}
