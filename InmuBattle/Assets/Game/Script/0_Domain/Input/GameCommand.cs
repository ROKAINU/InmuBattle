namespace Game.Domain
{
    /// <summary>
    /// ゲームコマンド（Union パターン）
    /// </summary>
    public abstract class GameCommand
    {
        /// <summary>ゲーム再開</summary>
        public sealed class ResumeCommand : GameCommand {}

        /// <summary>ゲーム一時停止</summary>
        public sealed class PauseCommand : GameCommand {}

        /// <summary>スコア加算</summary>
        public sealed class AddScoreCommand : GameCommand
        {
            public int Amount { get; }

            public AddScoreCommand(int amount)
            {
                Amount = amount;
            }
        }

        /// <summary>JSON 表示</summary>
        public sealed class ShowJsonCommand : GameCommand
        {
            public int Id { get; }

            public ShowJsonCommand(int id)
            {
                Id = id;
            }
        }
    }
}