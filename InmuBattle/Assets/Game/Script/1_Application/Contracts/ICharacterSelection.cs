using System.Collections.Generic;
using Game.Domain;

namespace Game.Application.Contracts
{
    public interface ICharacterSelection
    {
        /// <summary>表示順に並んだキャラ一覧</summary>
        IReadOnlyList<CharacterData> Characters { get; }

        /// <summary>現在選択中のキャラID</summary>
        string CurrentId { get; }

        void Select(string id);
    }
}