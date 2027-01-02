#nullable enable
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer.Unity;
using Game.Domain;
using Game.Application.Contracts;
using Game.Kernel;
using Game.Presentation.View;

namespace Game.Presentation
{
    /// <summary>
    /// 対戦状態をHUDに表示する。視点は常に自分（Player）。
    /// </summary>
    public sealed class GameMainHudPresenter : ITickable
    {
        private static readonly Color FullHpColor = Color.white;
        private static readonly Color LowHpColor = new Color32(0x86, 0, 0, 255);

        private readonly IStore<GameMainState> _store;
        private readonly GameMainUIInstance _ui;
        private readonly IOnlineMatch _match;

        private GameMainState? _shown;

        public GameMainHudPresenter(
            IStore<GameMainState> store,
            GameMainUIInstance ui,
            IOnlineMatch match)
        {
            _store = store;
            _ui = ui;
            _match = match;
        }

        public void Tick()
        {
            var state = _store.CurrentState;

            // 状態はイミュータブルなので、同じインスタンスなら描き直さない。
            if (ReferenceEquals(state, _shown)) return;
            _shown = state;

            var self = state.Player;
            var enemy = state.Enemy;
            var isMyTurn = state.ActiveTurn == TurnOwner.Player;
            var canOperate = isMyTurn && state.Result == BattleResult.Playing;

            _ui.TurnText.text = $"Turn {state.TurnNumber}";

            // 現在行動している側と待機している側。
            var activeSide = isMyTurn ? self : enemy;
            var waitingSide = isMyTurn ? enemy : self;

            // 追加エナジー：現在行動している側が、このターンに溜めた量。
            _ui.NextEnergyText.text = $"{activeSide.PendingEnergyGain}";

            // 攻撃表示。
            // 与えるダメージ：手番側が積んだ攻撃。
            _ui.OutgoingAttackText.text = $"{waitingSide.Attacked}";

            // 攻撃予告：手番側が受ける予定のダメージ。
            _ui.IncomingAttackText.text =
                $"{Math.Max(0, activeSide.Attacked - activeSide.Blocked)}";

            _ui.SelfBlockText.text = $"{activeSide.Blocked}";

            // 自分。
            _ui.SelfHealthText.text = $"{self.Health.Value}";
            _ui.SelfMaxHealthText.text = $"{CardGameRule.MaxHealth}";
            SetHealthBar(_ui.SelfHealthFill, self.Health.Value);

            SetEnergy(
                self,
                isMyTurn,
                _ui.SelfEnergyText,
                _ui.SelfBaseEnergyText,
                _ui.SelfEnergyOrbView);

            // 相手。
            _ui.EnemyHealthText.text = $"{enemy.Health.Value}";
            _ui.EnemyMaxHealthText.text = $"{CardGameRule.MaxHealth}";
            SetHealthBar(_ui.EnemyHealthFill, enemy.Health.Value);

            SetEnergy(
                enemy,
                !isMyTurn,
                _ui.EnemyEnergyText,
                _ui.EnemyBaseEnergyText,
                _ui.EnemyEnergyOrbView);

            // ステータス。
            _ui.SelfStatusText.text = FormatStatuses(self);
            _ui.EnemyStatusText.text = FormatStatuses(enemy);

            // ターン終了ボタン。
            _ui.EndTurnButton.interactable = canOperate;

            var buttonTransform = _ui.EndTurnButton.transform;
            var scale = buttonTransform.localScale;
            scale.y = isMyTurn ? 1f : -1f;
            buttonTransform.localScale = scale;

            // 手札。
            _ui.HandView.SetCharacter(_match.MyCharacterId);

            _ui.HandView.Show(
                self.Hand,
                i => canOperate &&
                     CardGameRule.CanPlayCard(state, TurnOwner.Player, i),
                effect => CardGameRule.PreviewAmount(
                    state,
                    TurnOwner.Player,
                    effect));

            _ui.OpponentHandView.SetCharacter(_match.OpponentCharacterId);
            _ui.OpponentHandView.Show(enemy.Hand.Length);

            // 山札・捨て札・排気札。
            _ui.DeckListView.SetDeck(self.Deck);
            _ui.DiscardListView.SetDiscard(self.DiscardPile);
            _ui.ExhaustListView.SetExhaust(self.ExhaustPile);

            // 勝敗。
            var isFinished = state.Result != BattleResult.Playing;
            _ui.ResultText.gameObject.SetActive(isFinished);

            if (isFinished)
            {
                _ui.ResultText.text = state.Result == BattleResult.PlayerWon
                    ? "あなたの勝ち"
                    : "あなたの負け";
            }
        }

        private static void SetEnergy(
            SideState side,
            bool isActive,
            TMP_Text energyText,
            TMP_Text baseText,
            EnergyOrbView orbs)
        {
            var amount = isActive
                ? side.Energy.Value
                : side.PendingEnergyGain;

            // 後攻の最初のターンだけは、+2ではなく初期エナジー(3)。
            var next = side.HasStartedTurn
                ? CardGameRule.EnergyPerTurn
                : side.Energy.Value;

            energyText.text = $"{amount}";
            baseText.text = $"+{next}";
            baseText.gameObject.SetActive(!isActive);

            // 行動中は現在のエナジー、待機中は次のターンの合計。
            orbs.Show(isActive ? amount : amount + next, isActive);
        }

        private static void SetHealthBar(Image fill, int health)
        {
            var ratio = (float)health / CardGameRule.MaxHealth;

            var t = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.InverseLerp(0.6f, 0.1f, ratio));

            fill.fillAmount = ratio;
            fill.color = Color.Lerp(FullHpColor, LowHpColor, t);
        }

        private static string FormatStatuses(SideState side)
            => string.Join("\n", side.Statuses
                .Where(p => p.Value != 0)
                .OrderBy(p => p.Key)
                .Select(p => $"{p.Key} {p.Value}"));
    }
}