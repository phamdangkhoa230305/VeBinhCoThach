using UnityEngine;

namespace VeBinhCoThach.Gameplay
{
    [CreateAssetMenu(menuName="Ve Binh/Battle controls artwork")]
    public sealed class BattleDockAssets : ScriptableObject
    {
        public Font InterfaceFont;
        public Font HeadingFont;
        public Sprite HeroPlate,GoldPlate,SpellWheel,ActivateDisc,DrawingPlate,DrawingGrid;
        public Sprite[] Portraits,SelectedPortraits;
    }
}
