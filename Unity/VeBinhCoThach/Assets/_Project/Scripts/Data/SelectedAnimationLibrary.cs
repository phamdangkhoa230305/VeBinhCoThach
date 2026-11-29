using System;
using System.Collections.Generic;
using UnityEngine;

namespace VeBinhCoThach.Data
{
    [Serializable]
    public sealed class CombatantDefinition
    {
        public string id, displayName;
        public bool defender;
        public GameObject prefab;
        public int health=100, damage=20, cost=100, reward=12;
        public float range=5, speed=1, recovery=.3f;
    }

    [CreateAssetMenu(menuName="Ve Binh/Selected Animation Library")]
    public sealed class SelectedAnimationLibrary : ScriptableObject
    {
        [SerializeField] private string _revision;
        [SerializeField] private SpriteClipDefinition[] _clips;
        [SerializeField] private CombatantDefinition[] _combatants;
        private Dictionary<string,SpriteClipDefinition> _lookup;
        private void OnEnable()=>_lookup=null;
        private void OnValidate()=>_lookup=null;
        public string Revision=>_revision;
        public SpriteClipDefinition[] Clips=>_clips;
        public CombatantDefinition[] Combatants=>_combatants;
        public SpriteClipDefinition Clip(string id)
        {
            if(_lookup==null){_lookup=new Dictionary<string,SpriteClipDefinition>();foreach(var c in _clips)if(c!=null)_lookup[c.Id]=c;}
            return _lookup.TryGetValue(id,out var clip)?clip:null;
        }
        public CombatantDefinition Unit(string id){foreach(var c in _combatants)if(c.id==id)return c;return null;}
        public void Configure(string revision,SpriteClipDefinition[] clips,CombatantDefinition[] combatants)
        { _revision=revision;_clips=clips;_combatants=combatants;_lookup=null; }
    }
}
