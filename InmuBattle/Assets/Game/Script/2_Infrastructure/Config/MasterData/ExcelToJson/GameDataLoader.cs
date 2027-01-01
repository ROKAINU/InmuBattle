using Game.Domain;
using UnityEngine;

// Infrastructure 層に置く。シーンより先に自動で読み込まれる
namespace Game.Infrastructure.MasterData
{
    public static class GameDataLoader
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Load()
        {
            var data = new GameData();
            foreach (var name in new[] { "Basic", "Cards", "Characters" })
            {
                var asset = Resources.Load<TextAsset>("MasterData/" + name);
                if (asset == null)
                {
                    Debug.LogError($"Resources/MasterData/{name}.json がありません");
                    return;
                }
                // ファイルに書かれている項目だけが上書きされる
                JsonUtility.FromJsonOverwrite(asset.text, data);
            }
            GameData.Current = data;
        }
    }
}