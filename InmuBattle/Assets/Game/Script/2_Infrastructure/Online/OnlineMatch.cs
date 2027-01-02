using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Security.Cryptography;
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
        private const string Server = "ws://localhost:5173";

        private readonly IStore<GameMainState> _store;
        private readonly ICharacterSelection _selection;
        private readonly ICardPlayedEffect _effect;
        private readonly Queue<Message> _queue = new Queue<Message>();
        private readonly CancellationTokenSource _disposeCts = new CancellationTokenSource();
        private bool _processing;
        private UniTaskCompletionSource _started;
        private WebSocket _socket;

        public bool IsFirst { get; private set; }
        public string MyCharacterId { get; private set; }
        public string OpponentCharacterId { get; private set; }

        // サーバーから受け取ったターン終了時刻
        public float TurnDeadline { get; private set; }

        public OnlineMatch(
            IStore<GameMainState> store,
            ICharacterSelection selection,
            ICardPlayedEffect effect)
        {
            _store = store;
            _selection = selection;
            _effect = effect;
        }

        public async UniTask ConnectAsync(CancellationToken ct)
        {
            var passphrase = MatchPassphrase.Value;

            // 空欄ならランダムマッチ
            var room = passphrase.Length == 0
                ? await FindRoomAsync(ct)
                : ToRoomId(passphrase);

            await JoinAsync(room, ct);
        }

        private static string ToRoomId(string passphrase)
        {
            // 大文字と小文字は区別しない
            var normalized = passphrase.ToUpperInvariant();

            // サーバーは4～12文字の英数字をそのまま部屋番号にできる
            if (normalized.Length >= 4 && normalized.Length <= 12)
                return normalized;

            // それ以外の長さは12文字に変換する
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(normalized));

            return BitConverter.ToString(hash, 0, 6).Replace("-", "");
        }

        private async UniTask JoinAsync(string room, CancellationToken ct)
        {
            _started = new UniTaskCompletionSource();

            _socket = new WebSocket(
                Server + "/room/" + room
                + "?character=" + Uri.EscapeDataString(_selection.CurrentId));

            _socket.OnMessage += bytes =>
                Receive(Encoding.UTF8.GetString(bytes));

            _socket.OnError += error =>
                Debug.LogWarning("通信エラー: " + error);

            _socket.OnClose += code =>
            {
                Debug.Log("切断: " + code);

                _started.TrySetException(
                    new InvalidOperationException("接続できません"));
            };

            _ = _socket.Connect();

            await _started.Task.AttachExternalCancellation(ct);
        }

        private async UniTask<string> FindRoomAsync(CancellationToken ct)
        {
            var found = new UniTaskCompletionSource<string>();
            var socket = new WebSocket(Server + "/match");

            socket.OnMessage += bytes =>
            {
                var message = JsonUtility.FromJson<Message>(
                    Encoding.UTF8.GetString(bytes));

                if (message.type == "matched")
                    found.TrySetResult(message.room);
            };

            socket.OnError += error =>
                Debug.LogWarning("通信エラー: " + error);

            socket.OnClose += _ =>
                found.TrySetException(
                    new InvalidOperationException("マッチングに失敗しました"));

            Debug.Log("対戦相手を探しています");

            _ = socket.Connect();

            try
            {
                return await found.Task.AttachExternalCancellation(ct);
            }
            finally
            {
                _ = socket.Close();
            }
        }

        public bool CanProcess(GameCommand command)
            => command is GameCommand.PlayCardCommand
                || command is GameCommand.EndTurnCommand
                || command is GameCommand.SurrenderCommand;

        public async UniTask<CommandResult> ProcessAsync(
            GameCommand command,
            CancellationToken token)
        {
            string json = null;

            if (command is GameCommand.PlayCardCommand play
                && play.Owner == TurnOwner.Player)
            {
                json = "{\"type\":\"play\",\"id\":" + play.CardInstanceId + "}";
            }
            else if (command is GameCommand.EndTurnCommand end
                && end.Owner == TurnOwner.Player)
            {
                json = "{\"type\":\"end\"}";
            }
            else if (command is GameCommand.SurrenderCommand)
            {
                json = "{\"type\":\"surrender\"}";
            }

            if (json == null
                || _socket == null
                || _socket.State != WebSocketState.Open)
            {
                return CommandResult.Fail(
                    "今は実行できません。",
                    CommandResultCode.InvalidArgument);
            }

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

            // サーバーから受け取った残り時間をローカルの時刻に変換
            TurnDeadline = Time.realtimeSinceStartup
                + Mathf.Max(0, message.remainingMs) / 1000f;

            // 演出中に次が届くことがあるので、順番待ちにする
            _queue.Enqueue(message);

            if (!_processing)
                ProcessQueueAsync(_disposeCts.Token).Forget();
        }

        // 届いた順に「演出 → 状態の反映」を行う
        private async UniTaskVoid ProcessQueueAsync(CancellationToken ct)
        {
            _processing = true;

            try
            {
                while (_queue.Count > 0)
                {
                    var message = _queue.Dequeue();
                    await PlayEventsAsync(message, ct);
                    Apply(message);
                }
            }
            finally
            {
                _processing = false;
            }
        }

        private async UniTask PlayEventsAsync(Message message, CancellationToken ct)
        {
            if (message.events == null) return;

            foreach (var e in message.events)
            {
                if (e.type != "cardPlayed") continue;

                try
                {
                    var characterId = e.mine ? MyCharacterId : OpponentCharacterId;
                    await _effect.PlayAsync(characterId, e.card, e.mine, ct);
                }
                catch (Exception ex) when (!(ex is OperationCanceledException))
                {
                    // 演出に失敗しても、状態は反映する
                    Debug.LogException(ex);
                }
            }
        }

        private void Apply(Message message)
        {
            var result = message.result == "win"
                ? BattleResult.PlayerWon
                : message.result == "lose"
                    ? BattleResult.EnemyWon
                    : BattleResult.Playing;

            IsFirst = message.youAreFirst;

            Debug.Log(
                $"あなたは{(IsFirst ? "先攻" : "後攻")} / " +
                $"{(message.yourTurn ? "自分" : "相手")}の番");

            MyCharacterId = message.you.character;
            OpponentCharacterId = message.opponent.character;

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
            var statuses = ImmutableDictionary<StatusType, int>.Empty;

            if (s.strength > 0)
                statuses = statuses.SetItem(StatusType.Strength, s.strength);

            if (s.gainOnAttack > 0)
                statuses = statuses.SetItem(
                    StatusType.GainStrengthOnBasicAttack,
                    s.gainOnAttack);

            if (s.giveOnAttack > 0)
                statuses = statuses.SetItem(
                    StatusType.GiveStrengthOnBasicAttack,
                    s.giveOnAttack);

            return new SideState(
                new Health(s.hp),
                Cards(s.deck, s.deckCount, hiddenId - 100),
                Cards(s.hand, s.handCount, hiddenId),
                Cards(s.discard, s.discardCount, hiddenId - 300),
                Cards(s.exhaust, s.exhaustCount, hiddenId - 500),
                new Energy(s.energy),
                s.pendingEnergy,
                true,
                s.attacked,
                s.blocked,
                statuses);
        }

        private static ImmutableArray<Card> Cards(
            CardData[] known,
            int count,
            int hiddenId)
        {
            if (known == null || known.Length == 0)
                return Hidden(count, hiddenId);

            var cards = ImmutableArray.CreateBuilder<Card>();

            foreach (var c in known)
                cards.Add(new Card(c.iid, CardLibrary.Find(c.def)));

            return cards.ToImmutable();
        }

        private static ImmutableArray<Card> Hidden(
            int count,
            int firstId)
        {
            var cards = ImmutableArray.CreateBuilder<Card>();

            for (var i = 0; i < count; i++)
                cards.Add(new Card(firstId - i, CardLibrary.Strike));

            return cards.ToImmutable();
        }

        public void Dispose()
        {
            _disposeCts.Cancel();

            if (_socket != null)
                _ = _socket.Close();
        }

        [Serializable]
        private class EventData
        {
            public string type;
            public bool mine;
            public int card;
        }

        [Serializable]
        private class CardData
        {
            public int iid;
            public int def;
        }

        [Serializable]
        private class Side
        {
            public int hp;
            public int energy;
            public int attacked;
            public int blocked;
            public int strength;
            public int gainOnAttack;
            public int giveOnAttack;
            public int pendingEnergy;

            public int handCount;
            public int deckCount;
            public int discardCount;
            public int exhaustCount;

            public CardData[] hand;
            public CardData[] deck;
            public CardData[] discard;
            public CardData[] exhaust;

            public string character;
        }

        [Serializable]
        private class Message
        {
            public string type;
            public string result;
            public string room;

            public int turn;
            public int remainingMs;

            public bool yourTurn;
            public bool youAreFirst;

            public Side you;
            public Side opponent;

            public EventData[] events;
        }
    }
}