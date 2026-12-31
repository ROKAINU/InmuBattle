#nullable enable
using VContainer.Unity;
using Game.Domain;
using Game.Infrastructure;
using Game.Kernel;
using Game.Presentation.View;
using System.Linq;

namespace Game.Presentation
{
    /// <summary>対戦状態をHUDに表示する</summary>
    public sealed class GameMainHudPresenter : ITickable
    {
        private readonly IStore<GameMainState> _store;
        private readonly GameMainUIInstance _ui;
        private readonly DebugSettingsSO _settings;
        private GameMainState? _shown;

        public GameMainHudPresenter(IStore<GameMainState> store, GameMainUIInstance ui,
            DebugSettingsSO settings)
        {
            _settings = settings;
            _store = store;
            _ui = ui;
        }

        public void Tick()
        {
            var state = _store.CurrentState;

            // 状態はイミュータブルなので、同じインスタンスなら描き直さない
            if (ReferenceEquals(state, _shown)) return;
            _shown = state;

            var viewer = _settings.ViewerOf(state);
            var self = viewer == TurnOwner.Player ? state.Player : state.Enemy;
            var enemy = viewer == TurnOwner.Player ? state.Enemy : state.Player;
            var canOperate = viewer == state.ActiveTurn
                && state.Result == BattleResult.Playing;

            _ui.TurnText.text = $"Turn {state.TurnNumber}";
            _ui.CurrentPlayerText.text = state.ActiveTurn == TurnOwner.Player ? "先攻の番" : "後攻の番";

            _ui.SelfHealthText.text = $"HP {self.Health}";
            _ui.SelfEnergyText.text = $"エナジー {self.Energy}";
            _ui.NextEnergyText.text = $"次の追加エナジー +{self.PendingEnergyGain}";
            _ui.IncomingAttackText.text = $"受ける攻撃 {self.Attacked}";
            _ui.SelfBlockText.text = $"防御 {self.Blocked}";

            _ui.EnemyHealthText.text = $"相手HP {enemy.Health}";
            _ui.EnemyEnergyText.text = $"相手エナジー {enemy.Energy}";
            _ui.OutgoingAttackText.text = $"攻撃予告 {enemy.Attacked}";
            _ui.SelfStatusText.text = FormatStatuses(self);
            _ui.EnemyStatusText.text = FormatStatuses(enemy);

            _ui.HandView.Show(
                self.Hand,
                i => canOperate && CardGameRule.CanPlayCard(state, viewer, i));
            _ui.OpponentHandView.Show(enemy.Hand.Length);
            _ui.DeckListView.SetDeck(self.Deck);

            _ui.ResultText.text = state.Result switch
            {
                BattleResult.PlayerWon => "先攻の勝ち",
                BattleResult.EnemyWon => "後攻の勝ち",
                BattleResult.Draw => "引き分け",
                _ => "",
            };
            _ui.EndTurnButton.interactable = canOperate;
        }

        private static string FormatStatuses(SideState side)
            => string.Join("\n", side.Statuses
                .Where(p => p.Value != 0)
                .OrderBy(p => p.Key) // 表示順を固定する
                .Select(p => $"{GetStatusName(p.Key)} {p.Value}"));

        // 日本語名にする場合は、ここを switch にする
        private static string GetStatusName(StatusType type)
            => type.ToString();
    }
}