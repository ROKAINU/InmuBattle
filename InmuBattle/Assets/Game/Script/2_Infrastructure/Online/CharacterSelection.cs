using System.Collections.Generic;
using System.Linq;
using Game.Application.Contracts;
using Game.Domain;
using UnityEngine;

namespace Game.Infrastructure
{
    public sealed class CharacterSelection : ICharacterSelection
    {
        private const string Key = "SelectedCharacter";

        public IReadOnlyList<CharacterData> Characters
            => GameData.Current.characters.OrderBy(c => c.order).ToList();

        public string CurrentId
        {
            get
            {
                var saved = PlayerPrefs.GetString(Key, "");
                // 未保存、または削除されたキャラならデフォルトにする
                return GameData.Current.characters.Any(c => c.id == saved)
                    ? saved
                    : GameData.Current.defaultCharacter;
            }
        }

        public void Select(string id)
        {
            if (!GameData.Current.characters.Any(c => c.id == id)) return;

            PlayerPrefs.SetString(Key, id);
            PlayerPrefs.Save();
        }
    }
}