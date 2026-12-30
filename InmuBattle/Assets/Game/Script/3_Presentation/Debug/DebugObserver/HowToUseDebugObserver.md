# DebugObserverについて
Presentationを一切作らなくても、ドメイン・アプリケーション層が正しく動いているかその都度確認できる

## 使用段階
DDD駆動で設計して基本的なゲームルールが完成した際に、それが正しく動作するかを確認するために用いる
1つの機能を実装するたびに確認するために用いる

## 層ごとの確認内容
- Domain（Store監視）
    状態が正しく変化しているかなど
    → StoreDebugObserver<T> がそのまま使える

- Application（実行順序の確認）
    Load → Initialize → Start → Run → Save
    の順序が正しいか、フェーズ遷移が起きているかなど
    → イベント購読型のDebugObserverが有用

- GameLoop（フェーズ確認）
    Playing → Paused → Playing の遷移が
    正しいタイミングで起きているかなど
    → GameState.OnStateChanged を監視するObserverが有用

---------------------------------------------

# StoreDebugObserver

## 目的
Storeの状態変化をログ出力する。
ドメイン・アプリケーション層のみ実装した段階で
動作確認するために使用する。

## 有効になるビルド
`UNITY_EDITOR` または `DEVELOPMENT_BUILD` のみ。
リリースビルドでは完全に除外される。

## 基本的な使い方

```csharp
// LifetimeScopeに登録するだけで動作する
#if UNITY_EDITOR || DEVELOPMENT_BUILD
builder.RegisterEntryPoint<StoreDebugObserver<GameGlobalState>>()
       .WithParameter("label", "GlobalState");
#endif
```

## 拡張例（メッセージ購読が必要な場合）

プロジェクト固有のイベントを監視したい場合は
このクラスを継承せず、同じ構造で別クラスを作る。

```csharp
#if UNITY_EDITOR || DEVELOPMENT_BUILD
public sealed class GameDebugObserver : IAsyncStartable, IDisposable
{
    private readonly IAsyncSubscriber<GameStartedMessage> _gameStarted;
    private IDisposable? _disposable;

    public UniTask StartAsync(CancellationToken ct)
    {
        var bag = new DisposableBag();
        bag.Add(_gameStarted.Subscribe((msg, _) =>
        {
            Log("[ゲーム開始]");
            return UniTask.CompletedTask;
        }));
        _disposable = bag;
        return UniTask.CompletedTask;
    }

    public void Dispose() => _disposable?.Dispose();

    private static void Log(string message)
        => UnityEngine.Debug.Log($"<color=cyan>[DEBUG]</color> {message}");
}
#endif
```

## 削除タイミング
リリース前に登録だけ外せばよい。
クラス自体は `#if` で除外されるため残しておいても問題ない。