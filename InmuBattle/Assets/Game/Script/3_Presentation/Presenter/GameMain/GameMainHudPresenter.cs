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
        private static readonly Color LowHpColor =
            new Color32(0x86, 0, 0, 255);

        private readonly IStore<GameMainState> _store;
        private readonly GameMainUIInstance _ui;
        private readonly IOnlineMatch _match;
        private readonly CharacterVisualSO _resource;

        private GameMainState? _shown;

        // タイマー演出
        private const float WarningSeconds = 10f;
        private Color? _timerColor;
        private Vector3? _timerScale;

        // 攻撃をすべて防いだときの色変化
        private const float FadeSeconds = 0.4f;
        private bool _blockedAll;
        private float _blockBlend;

        public GameMainHudPresenter(
            IStore<GameMainState> store,
            GameMainUIInstance ui,
            IOnlineMatch match,
            CharacterVisualSO resource)
        {
            _store = store;
            _ui = ui;
            _match = match;
            _resource = resource;
        }

        public void Tick()
        {
            // タイマー表示・警告アニメーション
            var remaining = Mathf.Max(
                0f,
                _match.TurnDeadline - Time.realtimeSinceStartup);

            _ui.TimeText.text = $"{Mathf.CeilToInt(remaining)}";

            AnimateTimer(remaining);
            AnimateBlockColor();

            var state = _store.CurrentState;

            // 状態はイミュータブルなので、同じインスタンスなら描き直さない。
            if (ReferenceEquals(state, _shown)) return;
            _shown = state;

            var self = state.Player;
            var enemy = state.Enemy;

            var isMyTurn = state.ActiveTurn == TurnOwner.Player;
            var canOperate =
                isMyTurn && state.Result == BattleResult.Playing;

            _ui.TurnText.text = $"Turn {state.TurnNumber}";

            // 現在行動している側と待機している側。
            var activeSide = isMyTurn ? self : enemy;
            var waitingSide = isMyTurn ? enemy : self;

            // 追加エナジー。
            _ui.NextEnergyText.text =
                $"{activeSide.PendingEnergyGain}";

            // 攻撃表示。
            _ui.OutgoingAttackText.text =
                $"{waitingSide.Attacked}";

            var incoming = Math.Max(
                0,
                activeSide.Attacked - activeSide.Blocked);

            _ui.IncomingAttackText.text = $"{incoming}";
            _ui.SelfBlockText.text = $"{activeSide.Blocked}";

            // 攻撃があって、全部防げたときだけ
            _blockedAll =
                activeSide.Attacked > 0 && incoming == 0;

            // 自分のステータス。
            _ui.SelfHealthText.text = $"{self.Health.Value}";
            _ui.SelfMaxHealthText.text = $"{CardGameRule.MaxHealth}";
            SetHealthBar(_ui.SelfHealthFill, self.Health.Value);

            SetEnergy(
                self,
                isMyTurn,
                _ui.SelfEnergyText,
                _ui.SelfBaseEnergyText,
                _ui.SelfEnergyOrbView);

            // 相手のステータス。
            _ui.EnemyHealthText.text = $"{enemy.Health.Value}";
            _ui.EnemyMaxHealthText.text = $"{CardGameRule.MaxHealth}";
            SetHealthBar(_ui.EnemyHealthFill, enemy.Health.Value);

            SetEnergy(
                enemy,
                !isMyTurn,
                _ui.EnemyEnergyText,
                _ui.EnemyBaseEnergyText,
                _ui.EnemyEnergyOrbView);

            // ステータス効果。
            _ui.SelfStatusText.text = FormatStatuses(self);
            _ui.EnemyStatusText.text = FormatStatuses(enemy);

            // 背景と立ち絵。
            var myVisual = _resource.Get(_match.MyCharacterId);
            var opponentVisual = _resource.Get(
                _match.OpponentCharacterId);

            // 背景は手番側のキャラクターに切り替える。
            var activeVisual = isMyTurn
                ? myVisual
                : opponentVisual;

            SetSprite(
                _ui.BackgroundImage,
                activeVisual?.background);

            // 立ち絵も手番側のキャラクターに切り替える。
            SetSprite(
                _ui.SelfPortraitImage,
                activeVisual?.portrait);

            // ターン終了ボタン。
            _ui.EndTurnButton.interactable = canOperate;

            var buttonTransform = _ui.EndTurnButton.transform;
            var scale = buttonTransform.localScale;
            scale.y = isMyTurn ? 1f : -1f;
            buttonTransform.localScale = scale;

            // 自分の手札。
            _ui.HandView.SetCharacter(_match.MyCharacterId);

            _ui.HandView.Show(
                self.Hand,
                i => canOperate &&
                     CardGameRule.CanPlayCard(
                         state,
                         TurnOwner.Player,
                         i),
                effect => CardGameRule.PreviewAmount(
                    state,
                    TurnOwner.Player,
                    effect));

            // 相手の手札。
            _ui.OpponentHandView.SetCharacter(
                _match.OpponentCharacterId);

            _ui.OpponentHandView.Show(enemy.Hand.Length);

            // 山札・捨て札・排気札。
            _ui.DeckListView.SetDeck(self.Deck);
            _ui.DiscardListView.SetDiscard(self.DiscardPile);
            _ui.ExhaustListView.SetExhaust(self.ExhaustPile);

            // 勝敗表示。
            var isFinished =
                state.Result != BattleResult.Playing;

            if (isFinished)
            {
                var resultSprite =
                    state.Result == BattleResult.PlayerWon
                        ? _ui.WinSprite
                        : _ui.LoseSprite;

                _ui.ResultImage.gameObject.SetActive(true);
                SetSprite(_ui.ResultImage, resultSprite);
            }
            else
            {
                _ui.ResultImage.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 攻撃をすべて防いだときの色変化。
        /// </summary>
        private void AnimateBlockColor()
        {
            // 防ぎきったら少しずつ変化し、それ以外はすぐ元に戻す。
            _blockBlend = _blockedAll
                ? Mathf.MoveTowards(
                    _blockBlend,
                    1f,
                    Time.deltaTime / FadeSeconds)
                : 0f;

            var t = Mathf.SmoothStep(
                0f,
                1f,
                _blockBlend);

            _ui.IncomingAttackText.color =
                _ui.IncomingAttackTextColor.Lerp(t);

            _ui.SelfBlockText.color =
                _ui.SelfBlockTextColor.Lerp(t);

            _ui.IncomingAttackBackground.color =
                _ui.IncomingAttackBackgroundColor.Lerp(t);
        }

        private static void SetSprite(
            Image image,
            Sprite? sprite)
        {
            image.sprite = sprite;
            image.enabled = sprite != null;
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

            // 後攻の最初のターンだけは、
            // +2ではなく初期エナジー(3)。
            var next = side.HasStartedTurn
                ? CardGameRule.EnergyPerTurn
                : side.Energy.Value;

            energyText.text = $"{amount}";
            baseText.text = $"+{next}";
            baseText.gameObject.SetActive(!isActive);

            // 行動中は現在のエナジー、
            // 待機中は次のターンの合計。
            orbs.Show(
                isActive ? amount : amount + next,
                isActive);
        }

        private static void SetHealthBar(
            Image fill,
            int health)
        {
            var ratio =
                (float)health / CardGameRule.MaxHealth;

            var t = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.InverseLerp(0.6f, 0.1f, ratio));

            fill.fillAmount = ratio;

            fill.color = Color.Lerp(
                FullHpColor,
                LowHpColor,
                t);
        }

        private static string FormatStatuses(SideState side)
            => string.Join(
                "\n",
                side.Statuses
                    .Where(p => p.Value != 0)
                    .OrderBy(p => p.Key)
                    .Select(p => $"{p.Key} {p.Value}"));

        /// <summary>
        /// 残り10秒以下で、数字が変わるたびに
        /// 「大きくなる→戻る→待つ」を繰り返す。
        /// </summary>
        private void AnimateTimer(float remaining)
        {
            const float PulseSeconds = 0.4f;

            var text = _ui.TimeText;

            _timerColor ??= text.color;
            _timerScale ??= text.transform.localScale;

            // 残り時間がない、または警告時間外なら通常表示。
            if (remaining <= 0f || remaining > WarningSeconds)
            {
                text.color = _timerColor.Value;
                text.transform.localScale = _timerScale.Value;
                return;
            }

            // 今の数字に変わってからの経過秒数（0～1）。
            var elapsed =
                Mathf.CeilToInt(remaining) - remaining;

            // 0→1→0 と動き、残りの時間は0のまま。
            var wave = elapsed < PulseSeconds
                ? Mathf.Sin(elapsed / PulseSeconds * Mathf.PI)
                : 0f;

            text.color = new Color32(
                0xDC,
                0x00,
                0x00,
                0xFF);

            text.transform.localScale =
                _timerScale.Value * Mathf.Lerp(1f, 1.3f, wave);
        }
    }
}