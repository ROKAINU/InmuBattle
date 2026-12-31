namespace Game.Domain
{
    /// <summary>
    /// 基本攻撃時、相手に筋力を付与する。
    /// </summary>
    public sealed class GiveStrengthOnBasicAttackStatus : StatusEffect
    {
        public override StatusType Type => StatusType.GiveStrengthOnBasicAttack;
        public override string Name => "基本攻撃時筋力付与";
    }
}