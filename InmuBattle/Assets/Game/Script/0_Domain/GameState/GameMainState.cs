using System;
using System.Collections.Immutable;

namespace Game.Domain
{
    public sealed class GameMainState
    {
        public SideState Player { get; } // 先行
        public SideState Enemy { get; } // 後攻
        public TurnNumber TurnNumber { get; }
        public TurnOwner ActiveTurn { get; }
        public BattleResult Result { get; }

        public GameMainState(
            SideState player,
            SideState enemy,
            TurnNumber turnNumber,
            TurnOwner activeTurn,
            BattleResult result)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
            Enemy = enemy ?? throw new ArgumentNullException(nameof(enemy));
            TurnNumber = turnNumber;
            ActiveTurn = activeTurn;
            Result = result;
        }

        public static GameMainState Default { get; } = new GameMainState(
            player: SideState.Default.With(
                energy: new Energy(2),
                hasStartedTurn: true),
            enemy: SideState.Default.With(
                energy: new Energy(3)),
            turnNumber: new TurnNumber(1),
            activeTurn: TurnOwner.Player,
            result: BattleResult.Playing);

        public GameMainState With(
            SideState player = null,
            SideState enemy = null,
            TurnNumber? turnNumber = null,
            TurnOwner? activeTurn = null,
            BattleResult? result = null) =>
            new GameMainState(
                player ?? Player,
                enemy ?? Enemy,
                turnNumber ?? TurnNumber,
                activeTurn ?? ActiveTurn,
                result ?? Result);

        public override string ToString() =>
            $"Player={Player.Health}, Enemy={Enemy.Health}, " +
            $"Turn={TurnNumber}, Active={ActiveTurn}, Result={Result}";
    }

    public readonly struct TurnNumber
    {
        public int Value { get; }

        public TurnNumber(int value)
        {
            Value = Math.Max(1, value);
        }

        public TurnNumber Next() => new TurnNumber(Value + 1);

        public override string ToString() => Value.ToString();
    }

    public enum TurnOwner
    {
        Player,
        Enemy
    }

    public enum BattleResult
    {
        Playing,
        PlayerWon,
        EnemyWon,
        Draw
    }
}