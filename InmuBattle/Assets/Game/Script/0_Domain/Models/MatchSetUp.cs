using System;

namespace Game.Domain
{
    public sealed class MatchSetUp
    {
        public CharacterDefinition Player { get; }
        public CharacterDefinition Enemy { get; }

        public MatchSetUp(CharacterDefinition player, CharacterDefinition enemy)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
            Enemy = enemy ?? throw new ArgumentNullException(nameof(enemy));
        }
    }
}