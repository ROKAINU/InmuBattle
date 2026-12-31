namespace Game.Domain
{
    /// <summary>バフ・デバフの種類。並び順が適用順になる</summary>
    public enum StatusType
    {
        Strength = 1, // 筋力
        GainStrengthOnBasicAttack = 2,
        GiveStrengthOnBasicAttack = 3,
    }
}