using UnityEngine;

namespace VeBinhCoThach.Data
{
    [CreateAssetMenu(menuName = "Ve Binh/Sprite Clip")]
    public sealed class SpriteClipDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private Sprite[] _frames;
        [SerializeField] private float[] _durations;
        [SerializeField] private bool _loop;
        [SerializeField] private float _sourceReference;
        [SerializeField] private float[] _eventTimes = System.Array.Empty<float>();
        [SerializeField] private Vector2[] _emitters = System.Array.Empty<Vector2>();
        public string Id => _id;
        public Sprite[] Frames => _frames;
        public float[] Durations => _durations;
        public bool Loop => _loop;
        public float SourceReference => _sourceReference;
        public float[] EventTimes => _eventTimes;
        public Vector2[] Emitters => _emitters;
        public float Duration { get { float result=0;foreach(float d in _durations)result+=d;return result; } }
        public void Configure(string id, Sprite[] frames, float[] durations, bool loop, float reference)
        { _id=id; _frames=frames; _durations=durations; _loop=loop; _sourceReference=reference; }
        public void ConfigureEvents(float[] times, Vector2[] emitters)
        { _eventTimes=times??System.Array.Empty<float>();_emitters=emitters??System.Array.Empty<Vector2>(); }
    }
}
