namespace Game.Domain
{
    /// <summary>筋力: 全ての攻撃にスタック数を加算する</summary>
    public sealed class StrengthStatus : StatusEffect
    {
        public override StatusType Type => StatusType.Strength;
        public override string Name => "筋力";

        public override int ModifyAttack(int attack, int stacks)
            => checked(attack + stacks);
    }
}