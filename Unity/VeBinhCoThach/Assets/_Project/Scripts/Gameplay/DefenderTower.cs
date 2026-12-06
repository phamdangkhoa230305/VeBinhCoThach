using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    public enum DefenderKind { Archer=0, Cannon=1, Fire=1, Frost=2, Lightning=3 }
    public abstract class DefenderTower : MonoBehaviour
    {
        protected BattleSession Battle;
        public int Tier { get; protected set; }
        public int InvestedGold { get; protected set; }
        public int PadIndex { get; protected set; }
        public abstract DefenderKind Kind { get; }
        public string DisplayName => DefenderRoster.Name(Kind);
        public string SkillName => DefenderRoster.Skill(Kind);
        public DefenderTier[] Tiers => Battle.Tiers(Kind);
        public DefenderTier Stats => Tiers[Tier];
        public abstract Vector3 Muzzle { get; }
        public abstract bool IsUsingSkill { get; }
        public abstract float SkillCooldownRemaining { get; }
        public abstract float SkillCooldownLength { get; }
        public abstract float SkillDuration { get; }
        public abstract float SkillElapsed { get; }
        public abstract int SkillCasts { get; protected set; }
        public abstract int SkillShotsFired { get; protected set; }
        public abstract int NormalShotsFired { get; protected set; }
        public const int NormalAttacksPerSkill = 3;
        public int NormalAttacksTowardSkill { get; private set; }
        public bool SkillReady => NormalAttacksTowardSkill >= NormalAttacksPerSkill;
        protected void RecordNormalAttack()
        {
            NormalAttacksTowardSkill = Mathf.Min(NormalAttacksPerSkill, NormalAttacksTowardSkill + 1);
        }
        protected void ConsumeSkillCharge() => NormalAttacksTowardSkill = 0;
        internal void PrepareSkillPresentation(int stars)
        {
            if(Battle==null || !Battle.IsSkillPresentation)
                throw new System.InvalidOperationException("Only the hall sandbox may prime a presentation skill.");
            Tier=Mathf.Clamp(stars-1,0,Tiers.Length-1);
            NormalAttacksTowardSkill=NormalAttacksPerSkill;
        }
        protected void InitializeBase(BattleSession battle,int pad)
        {
            Battle=battle;PadIndex=pad;Tier=0;InvestedGold=battle.Price(Kind);
            NormalAttacksTowardSkill = 0;
        }
        public abstract void Initialize(BattleSession battle,int pad);
        public virtual bool TryUpgrade()
        {
            if(!Battle.CanManage || Tier>=Tiers.Length-1 || !Battle.Wallet.TrySpend(Stats.UpgradeCost)) return false;
            InvestedGold+=Stats.UpgradeCost;Tier++;return true;
        }
    }
}
