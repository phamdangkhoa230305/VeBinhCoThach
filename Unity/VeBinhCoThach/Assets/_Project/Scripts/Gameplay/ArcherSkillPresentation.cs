using UnityEngine;
using VeBinhCoThach.Core;

namespace VeBinhCoThach.Gameplay
{
    // Presentation is rooted at the feet; the pad/targeting root never moves.
    [DisallowMultipleComponent, RequireComponent(typeof(ActorVisual))]
    public sealed class ArcherSkillPresentation : MonoBehaviour
    {
        [SerializeField, Range(1,1.4f)] private float _castScale=1.22f;
        private Transform _pose;
        public Transform Pose => _pose;
        private void Awake()
        {
            var visual=GetComponent<ActorVisual>().Renderer.transform;
            var holder=new GameObject("Skill presentation");
            _pose=holder.transform;_pose.SetParent(visual.parent,false);
            visual.SetParent(_pose,false);
        }
        public void Apply(float elapsed,float duration,float[] releases)
        {
            if(GetComponent<BattleActorView>().UsesSelectedAnimation){ResetPose();return;}
            float grow=Ease(0,.48f,elapsed)*(1-Ease(duration-.48f,duration,elapsed));
            float prepare=Mathf.Sin(Mathf.PI*Ease(0,.8f,elapsed));
            float aim=Ease(.3f,.85f,elapsed)*(1-Ease(duration-.52f,duration-.08f,elapsed));
            float recoil=0;
            for(int i=0;i<releases.Length;i++)
            {
                float age=elapsed-releases[i];
                recoil+=Ease(0,.045f,age)*(1-Ease(.045f,.19f,age));
            }
            float size=1+(_castScale-1)*grow;
            _pose.localScale=new Vector3(size,size*(1-.045f*prepare-.018f*recoil),1);
            _pose.localPosition=new Vector3(-.035f*prepare-.065f*recoil,0,0);
            _pose.localRotation=Quaternion.Euler(0,0,3.2f*prepare-2*aim+3.4f*recoil);
        }
        public Vector3 Muzzle(Vector2 approvedOffset) => GetComponent<BattleActorView>().UsesSelectedAnimation?GetComponent<BattleActorView>().Emitter:_pose.TransformPoint(approvedOffset);
        public void ResetPose()
        {
            if(_pose==null)return;
            _pose.localPosition=Vector3.zero;_pose.localRotation=Quaternion.identity;_pose.localScale=Vector3.one;
        }
        private static float Ease(float start,float end,float time) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,time));
        private void OnDisable() { ResetPose(); }
    }
}
