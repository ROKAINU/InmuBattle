namespace Game.Domain
{
    /// <summary>
    /// 基本攻撃時、自分に筋力を付与する。
    /// </summary>
    public sealed class GainStrengthOnBasicAttackStatus : StatusEffect
    {
        public override StatusType Type => StatusType.GainStrengthOnBasicAttack;
        public override string Name => "基本攻撃時筋力獲得";
    }
}