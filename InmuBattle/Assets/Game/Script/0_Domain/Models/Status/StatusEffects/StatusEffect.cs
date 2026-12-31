namespace Game.Domain
{
    /// <summary>
    /// ステータス共通の型。効くタイミングを定義し、必要なものだけ上書きする。
    /// スタック数は SideState 側が持つ。
    /// </summary>
    public abstract class StatusEffect
    {
        public abstract StatusType Type { get; }
        public abstract string Name { get; }

        // 値を変える（筋力、脱力、脆弱、敏捷など）
        public virtual int ModifyAttack(int attack, int stacks) => attack;
        public virtual int ModifyDamageTaken(int damage, int stacks) => damage;
        public virtual int ModifyBlock(int block, int stacks) => block;

        // 状態を変える（毒、再生、ターンごとの減少など）
        public virtual SideState OnTurnStart(SideState owner, int stacks) => owner;
        public virtual SideState OnTurnEnd(SideState owner, int stacks) => owner;
    }
}