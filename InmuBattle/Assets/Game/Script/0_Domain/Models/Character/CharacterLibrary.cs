namespace Game.Domain
{
    /// <summary>全キャラの定義（名前と中身は仮）</summary>
    public static class CharacterLibrary
    {
        public static readonly CharacterDefinition Power = new CharacterDefinition(
            "メカインムチャーハン師匠",
            SkillType.StrengthResonance,
            (CardLibrary.GetStrength, 3));

        public static readonly CharacterDefinition Drawer = new CharacterDefinition(
            "マゾチュウ",
            SkillType.Pollution,
            (CardLibrary.Draw, 3));
    }
}