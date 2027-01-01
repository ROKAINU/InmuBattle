using System;
using System.Collections.Immutable;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Domain;
using Game.Application.Contracts;
using Game.Application.Runner;
using Game.Kernel;
using Game.Kernel.Utils.Cysharp;
using NativeWebSocket;
using UnityEngine;

namespace Game.Infrastructure
{
    /// <summary>
    /// 操作をサーバーに送り、届いた状態を Store に反映する。
    /// 画面上は常に「自分 = Player、相手 = Enemy」。
    /// </summary>
    public sealed class OnlineMatch : IGameCommandProcessor, IOnlineMatch, IDisposable
    {
        private const string Url = "ws://localhost:5173/room/game0001";

        private readonly IStore<GameMainState> _store;
        private readonly UniTaskCompletionSource _started = new UniTaskCompletionSource();
        private WebSocket _socket;

        public OnlineMatch(IStore<GameMainState> store) => _store = store;

        public UniTask ConnectAsync(CancellationToken ct)
        {
            _socket = new WebSocket(Url);
            _socket.OnMessage += bytes => Receive(Encoding.UTF8.GetString(bytes));
            _socket.OnError += error => Debug.LogWarning("通信エラー: " + error);
            _socket.OnClose += code =>
            {
                Debug.Log("切断: " + code);
                _started.TrySetException(new InvalidOperationException("接続できません"));
            };

            // Connect は切断まで戻らないので、ここでは待たない
            _ = _socket.Connect();
            return _started.Task.AttachExternalCancellation(ct);
        }

        public bool CanProcess(GameCommand command)
            => command is GameCommand.PlayCardCommand
                || command is GameCommand.EndTurnCommand;

        public async UniTask<CommandResult> ProcessAsync(GameCommand command, CancellationToken token)
        {
            string json = null;

            if (command is GameCommand.PlayCardCommand play && play.Owner == TurnOwner.Player)
                json = "{\"type\":\"play\",\"id\":" + play.CardInstanceId + "}";
            else if (command is GameCommand.EndTurnCommand end && end.Owner == TurnOwner.Player)
                json = "{\"type\":\"end\"}";

            if (json == null || _socket == null || _socket.State != WebSocketState.Open)
                return CommandResult.Fail("今は実行できません。", CommandResultCode.InvalidArgument);

            await _socket.SendText(json);
            return CommandResult.Success;
        }

        private void Receive(string json)
        {
            var message = JsonUtility.FromJson<Message>(json);
            if (message.type != "state")
            {
                Debug.Log("サーバー: " + json);
                return;
            }

            var result = message.result == "win" ? BattleResult.PlayerWon
                : message.result == "lose" ? BattleResult.EnemyWon
                : BattleResult.Playing;

            var next = new GameMainState(
                ToSide(message.you, -1000),
                ToSide(message.opponent, -2000),
                new TurnNumber(message.turn),
                message.yourTurn ? TurnOwner.Player : TurnOwner.Enemy,
                result);

            _store.Dispatch(_ => next);
            _started.TrySetResult();
        }

        private static SideState ToSide(Side s, int hiddenId)
        {
            var hand = ImmutableArray.CreateBuilder<Card>();
            if (s.hand != null && s.hand.Length > 0)
            {
                foreach (var c in s.hand)
                    hand.Add(new Card(c.iid, CardLibrary.Find(c.def)));
            }
            else
            {
                // 相手の手札は枚数だけ分かるので、仮のカードで埋める
                hand.AddRange(Hidden(s.handCount, hiddenId));
            }

            var statuses = ImmutableDictionary<StatusType, int>.Empty;
            if (s.strength > 0) statuses = statuses.SetItem(StatusType.Strength, s.strength);
            if (s.gainOnAttack > 0) statuses = statuses.SetItem(StatusType.GainStrengthOnBasicAttack, s.gainOnAttack);
            if (s.giveOnAttack > 0) statuses = statuses.SetItem(StatusType.GiveStrengthOnBasicAttack, s.giveOnAttack);

            var deck = ImmutableArray.CreateBuilder<Card>();
            if (s.deck != null && s.deck.Length > 0)
            {
                foreach (var c in s.deck)
                    deck.Add(new Card(c.iid, CardLibrary.Find(c.def)));
            }
            else
            {
                deck.AddRange(Hidden(s.deckCount, hiddenId - 100));
            }

            return new SideState(
                new Health(s.hp),
                deck.ToImmutable(),
                hand.ToImmutable(),
                Hidden(s.discardCount, hiddenId - 300),
                Hidden(s.exhaustCount, hiddenId - 500),
                new Energy(s.energy),
                s.pendingEnergy,
                true,
                s.attacked,
                s.blocked,
                statuses);
        }

        // 中身を知らないカード。枚数表示にだけ使う
        private static ImmutableArray<Card> Hidden(int count, int firstId)
        {
            var cards = ImmutableArray.CreateBuilder<Card>();
            for (var i = 0; i < count; i++)
                cards.Add(new Card(firstId - i, CardLibrary.Strike));
            return cards.ToImmutable();
        }

        public void Dispose()
        {
            if (_socket != null) _ = _socket.Close();
        }

        [Serializable] private class CardData { public int iid; public int def; }

        [Serializable]
        private class Side
        {
            public int hp, energy, attacked, blocked, strength, gainOnAttack, giveOnAttack, pendingEnergy;
            public int handCount, deckCount, discardCount, exhaustCount;
            public CardData[] hand;
            public CardData[] deck;
        }

        [Serializable]
        private class Message
        {
            public string type, result;
            public int turn;
            public bool yourTurn;
            public Side you, opponent;
        }
    }
}