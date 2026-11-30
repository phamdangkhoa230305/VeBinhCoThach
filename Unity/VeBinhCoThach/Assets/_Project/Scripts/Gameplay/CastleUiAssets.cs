using UnityEngine;

namespace VeBinhCoThach.Gameplay
{
    [CreateAssetMenu(menuName = "Ve Binh/Castle UI")]
    public sealed class CastleUiAssets : ScriptableObject
    {
        public Font InterfaceFont;
        public BattleSettings[] Maps;

        [Header("Castle artwork")]
        public Sprite HallBackground;
        public Sprite CollectionBackground;
        public Sprite HallTitle;
        public Sprite HeroesTitle;
        public Sprite RelicsTitle;
        public Sprite HomeHeroes;
        public Sprite HomeRelics;
        public Sprite CollectionList;
        public Sprite HeroDisplay;
        public Sprite HeroInfo;
        public Sprite RelicInfo;

        [Header("Campaign artwork")]
        public Font CampaignBodyFont;
        public Font CampaignHeadingFont;
        public Sprite World;
        public Sprite RegionNormal;
        public Sprite RegionSelected;
        public Sprite MissionPanel;
        public Sprite CastleLabel;
        public Sprite PrimaryButton;
    }
}
