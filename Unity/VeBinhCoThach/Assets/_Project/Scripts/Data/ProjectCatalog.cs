using UnityEngine;

namespace VeBinhCoThach.Data
{
    [CreateAssetMenu(menuName = "Ve Binh/Project Catalog")]
    public sealed class ProjectCatalog : ScriptableObject
    {
        [SerializeField] private UnitDefinition[] _units;
        [SerializeField] private LevelDefinition[] _levels;
        [SerializeField] private SpriteClipDefinition[] _clips;
        [SerializeField] private string _apiBaseUrl="http://127.0.0.1:18801";
        [SerializeField] private bool _developmentEndpoint=true;
        [SerializeField] private string _gestureModelVersion="gesture-quickdraw-zigzag-3class-v1";
        [SerializeField,Range(0,1)] private float _gestureConfidenceThreshold=.55f;
        public UnitDefinition[] Units=>_units;
        public LevelDefinition[] Levels=>_levels;
        public SpriteClipDefinition[] Clips=>_clips;
        public bool DevelopmentEndpoint=>_developmentEndpoint;
        public string ApiBaseUrl=>_apiBaseUrl;
        public string GestureModelVersion=>_gestureModelVersion;
        public float GestureConfidenceThreshold=>_gestureConfidenceThreshold;
        public void Configure(UnitDefinition[] units,LevelDefinition[] levels,SpriteClipDefinition[] clips)
        { _units=units; _levels=levels; _clips=clips; }
    }
}
