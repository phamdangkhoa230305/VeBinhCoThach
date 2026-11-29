using System;
using UnityEngine;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Core
{
    /// <summary>One registered cel on a visual child; never animates the actor root.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteAnimationPlayer : MonoBehaviour
    {
        [SerializeField] private SpriteClipDefinition _initial;
        [SerializeField] private SpriteRenderer _renderer;
        private SpriteClipDefinition _clip;
        private float _time,_duration;
        private int _frame;
        private bool _complete;
        public event Action<int> Released;
        public event Action Completed;
        public SpriteRenderer Renderer=>_renderer;
        public SpriteClipDefinition Clip=>_clip;
        public float Elapsed=>_time;
        public int Frame=>_frame;
        public bool IsComplete=>_complete;
        public float Speed { get; set; }=1;
        public bool Flip { get=>_renderer.flipX;set=>_renderer.flipX=value; }
        public Vector3 Emitter
        {
            get
            {
                var point=_clip!=null&&_clip.Emitters.Length>_frame?_clip.Emitters[_frame]:new Vector2(.45f,1.25f);
                if(Flip)point.x=-point.x;
                return transform.TransformPoint(point);
            }
        }
        private void Awake(){if(_renderer==null)_renderer=GetComponent<SpriteRenderer>();if(_initial!=null)Play(_initial);}
        private void Update()=>Advance(Time.deltaTime*Speed);
        public void Configure(SpriteRenderer renderer,SpriteClipDefinition initial){_renderer=renderer;_initial=initial;Play(initial);}
        public bool Play(SpriteClipDefinition clip)
        {
            if(clip==null||clip.Frames.Length==0)return false;
            _clip=clip;_time=0;_duration=clip.Duration;_frame=0;_complete=false;
            if(_renderer==null)_renderer=GetComponent<SpriteRenderer>();
            _renderer.sprite=clip.Frames[0];return true;
        }
        public void Seek(float time){if(_clip==null)return;_time=Mathf.Clamp(time,0,_duration);Draw();}
        public void Advance(float delta)
        {
            if(_clip==null||_complete||delta<=0)return;
            var active=_clip;float before=_time,after=before+delta;
            _time=Mathf.Min(after,_duration);Draw();
            for(int i=0;i<active.EventTimes.Length;i++)
                if(active.EventTimes[i]>=before&&active.EventTimes[i]<after){Released?.Invoke(i);if(_clip!=active)return;}
            if(after<_duration)return;
            if(active.Loop){_time=after%_duration;Draw();}
            else{_complete=true;Completed?.Invoke();}
        }
        private void Draw()
        {
            float at=0;_frame=_clip.Frames.Length-1;
            for(int i=0;i<_clip.Frames.Length;i++){at+=_clip.Durations[i];if(_time<at){_frame=i;break;}}
            _renderer.sprite=_clip.Frames[_frame];
        }
    }
}
