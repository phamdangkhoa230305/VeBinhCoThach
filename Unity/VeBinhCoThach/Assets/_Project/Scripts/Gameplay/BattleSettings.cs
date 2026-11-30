using System;
using UnityEngine;
using VeBinhCoThach.Data;
namespace VeBinhCoThach.Gameplay
{
    [Serializable] public sealed class EnemyStats
    {
        public string Id;
        public string DisplayName;
        public bool IsBoss;
        [Min(.5f)] public float VisualScale = 1;
        [Range(0,.85f)] public float ArmorReduction;
        public bool IsFlying;
        public EnemyAgent Prefab;
        [Min(1)] public int Health = 40;
        [Min(.1f)] public float Speed = 1.65f;
        [Min(0)] public int Bounty = 12;
        [Min(1)] public int CastleDamage = 1;
    }
    [Serializable] public sealed class SpawnGroup
    {
        public int EnemyIndex;
        public int RouteIndex = -1;
        [Min(1)] public int Count = 5;
        [Min(.1f)] public float Interval = 1;
    }
    [Serializable] public sealed class BattleWave
    {
        public string Title;
        public SpawnGroup[] Groups;
        [Min(.1f)] public float HealthMultiplier = 1;
        [Min(0)] public int ClearBonus = 25;
    }
    [Serializable] public sealed class DefenderTier
    {
        public int Damage = 18;
        public float Range = 4.6f;
        public float AttackPeriod = 1.3f;
        public int UpgradeCost = 110;
        public float BlastRadius = 1.15f;
        [Range(0,1)] public float ArmorPenetration;
    }
    [Serializable] public sealed class ArcherSkillSettings
    {
        public SpriteClipDefinition Animation;
        public SpriteClipDefinition ArrowVfx;
        [Min(0)] public float InitialCooldown = 4;
        [Min(.1f)] public float Cooldown = 12;
        [Min(.1f)] public float DamageMultiplier = 1;
        // Approved skill frames 5, 8 and 9 (zero based), each held for .2s.
        public float[] ReleaseTimes = { 1f, 1.6f, 1.8f };
        public Vector2[] MuzzleOffsets = { new Vector2(.48f,.98f), new Vector2(.5f,.92f), new Vector2(.5f,.86f) };
    }
    [Serializable] public sealed class CannonSkillSettings
    {
        public SpriteClipDefinition Animation;
        public SpriteClipDefinition Vfx;
        public float InitialCooldown=5;
        public float Cooldown=14;
        public float ReleaseTime=1.2f;
        public float DamageMultiplier=2.2f;
        public float RadiusMultiplier=1.4f;
        public Vector2 NormalMuzzle=new Vector2(.74f,.62f);
        public Vector2 SkillMuzzle=new Vector2(.68f,.52f);
    }
    [CreateAssetMenu(menuName="Ve Binh/Gameplay/Forest battle settings")]
    public sealed class BattleSettings : ScriptableObject
    {
        public LevelDefinition Level;
        public int CampaignLevel = 1;
        public ProjectCatalog Catalog;
        public SelectedAnimationLibrary SelectedAnimations;
        public DefenderTower[] SelectedDefenderPrefabs;
        public DefenderTier[] FrostTiers,LightningTiers;
        public ArcherTower ArcherPrefab;
        public ArrowProjectile ArrowPrefab;
        public CannonTower CannonPrefab;
        public CannonballProjectile CannonballPrefab;
        public DefenderTier[] CannonTiers;
        public CannonSkillSettings CannonSkill = new CannonSkillSettings();
        public int CannonPrice = 150;
        public Material SpriteMaterial;
        public Material LightningRibbonMaterial;
        public EnemyStats[] Enemies;
        public BattleWave[] Waves;
        public DefenderTier[] ArcherTiers;
        public ArcherSkillSettings ArcherSkill = new ArcherSkillSettings();
        public int StartingGold = 240;
        [Min(0)] public float FirstWaveDelay = 5;
        [Min(0)] public float WaveInterval = 15;
        public int CastleHealth = 20;
        public int ArcherPrice = 90;
        [Range(0,1)] public float SellFraction = .7f;
    }
}
