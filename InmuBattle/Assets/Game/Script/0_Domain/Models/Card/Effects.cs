namespace Game.Domain
{
    /// <summary>効果を短く書くためのヘルパー</summary>
    public static class Effects
    {
        public static CardEffect Attack(int amount)
            => new CardEffect(CardEffectType.QueueAttack, CardTarget.Opponent, amount);

        public static CardEffect Block(int amount)
            => new CardEffect(CardEffectType.GainBlock, CardTarget.Self, amount);

        public static CardEffect NextEnergy(int amount)
            => new CardEffect(CardEffectType.GainEnergyNextTurn, CardTarget.Self, amount);

        public static CardEffect Draw(int count)
            => new CardEffect(CardEffectType.DrawCards, CardTarget.Self, count);

        public static CardEffect Strength(int stacks)
            => new CardEffect(
                CardEffectType.ApplyStatus, CardTarget.Self, stacks,
                (int)StatusType.Strength);
    }
}