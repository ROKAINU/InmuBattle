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

        /// <summary>降参</summary>
        public sealed class SurrenderCommand : GameCommand {}

        /// <summary>カード使用</summary>
        public sealed class PlayCardCommand : GameCommand
        {
            public TurnOwner Owner { get; }
            public int CardInstanceId { get; }

            public PlayCardCommand(TurnOwner owner, int cardInstanceId)
            {
                Owner = owner;
                CardInstanceId = cardInstanceId;
            }
        }

        /// <summary>ターン終了</summary>
        public sealed class EndTurnCommand : GameCommand
        {
            public TurnOwner Owner { get; }

            public EndTurnCommand(TurnOwner owner)
            {
                Owner = owner;
            }
        }
    }
}