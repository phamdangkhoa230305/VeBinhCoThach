using UnityEngine;

namespace VeBinhCoThach.Data
{
    public enum UnitCategory { Defender, Enemy }
    [CreateAssetMenu(menuName = "Ve Binh/Unit Definition")]
    public sealed class UnitDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private UnitCategory _category;
        [SerializeField] private SpriteClipDefinition[] _clips;
        [Header("Draft values — balance before gameplay acceptance")]
        [SerializeField, Min(1)] private int _baseHealth=100;
        [SerializeField, Min(0)] private int _baseDamage=10;
        [SerializeField, Min(0)] private int _cost=100;
        [SerializeField, Min(0)] private float _range=4;
        public int BaseHealth=>_baseHealth;
        public int BaseDamage=>_baseDamage;
        public int Cost=>_cost;
        public float Range=>_range;
        public string Id=>_id;
        public string DisplayName=>_displayName;
        public UnitCategory Category=>_category;
        public SpriteClipDefinition[] Clips=>_clips;
        public void Configure(string id,string displayName,UnitCategory category,SpriteClipDefinition[] clips)
        { _id=id; _displayName=displayName; _category=category; _clips=clips; }
    }
}
