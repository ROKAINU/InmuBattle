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

        /// <summary>カード使用</summary>
        public sealed class PlayCardCommand : GameCommand
        {
            public TurnOwner Owner { get; }
            public int HandIndex { get; }

            public PlayCardCommand(TurnOwner owner, int handIndex)
            {
                Owner = owner;
                HandIndex = handIndex;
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