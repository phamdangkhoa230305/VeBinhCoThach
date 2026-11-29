using System;
namespace VeBinhCoThach.Gameplay
{
    public sealed class BattleWallet
    {
        public int Gold { get; private set; }
        public BattleWallet(int startingGold) { Gold = Math.Max(0, startingGold); }
        public bool TrySpend(int amount)
        {
            if (amount < 0 || amount > Gold) return false;
            Gold -= amount;
            return true;
        }
        public void Credit(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Gold += amount;
        }
    }
}
