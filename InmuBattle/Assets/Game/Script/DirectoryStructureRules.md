以下のガイドは絶対的な方針です。

#### 基本原則
    変更に強く・テストしやすく・バグを追いやすいコードにすることが求められる

### Domain-Driven Clean Architecture
    ドメイン知識（業務・ゲームルール）を中心に据え、UI・DB・フレームワークへの依存を外側へ追い出す設計思想

    ゲームのルールを、UnityやUIなどの都合から完全に切り離して管理できることが求められる

## 原則1-1:依存の向きは一方向

    どの層を変更すると何に影響するかが明確にできるため必要

    Kernel(Core)
    ↑○ ↓×
    Domain
    ↑○ ↓×
    Application
    ↑○ ↓×
    Kernel.Utils(NotPure)
    ↑○ ↓×
    Infrastructure
    ↑○ ↓×
    Presentation

    各層は自分より下の層のみに依存
    下位層が上位層に依存することは禁止

## 原則1-2: 「何を知っているか」で層を決定する

    UIを丸ごと差し替えてもゲームロジックが壊れないなど、ゲームの根底であるほど安定させるために必要

    Domain: ゲームルール
    Application: 進行制御（いつ何をするか）
    Infrastructure: 外部リソース（ファイル、乱数、時間）
    Presentation: 見た目・音・演出
    Kernel: どの層でも再利用できる汎用部品

## 原則1-3: Domain は最も純粋

    Unityなしでゲームロジックのテストができたり、フレームワークの変更に強くなるため必要

    Domain層の制約:
    - C# のみ（Unity型 なし）
    - 入力 → 出力 が決定的（テスト可能）
    - 副作用 なし（ファイルI/O, ネット通信 なし）
    - 非同期処理 の前提 なし（UniTask依存もなし）

### Reduxパターン
    Reduxは状態を一元管理し、不変性を保ちながら状態遷移を行うパターン

    予測可能で・テストしやすく・バグを追いやすいコードにすることが求められる

## 原則2-1:StateはImmutable(不変)

    「いつ・何が・どう変わったか」という状態の変化を追跡できるようにするために必要

    状態を直接書き換えると
    1.バグの発見が困難になり、どこで値が変わったかわからない
    2.デバッグ・タイムトラベル（状態の巻き戻し）ができない
    3.複数箇所から同時に状態を変えられると予測不能な動作になる

    これに対して新しいオブジェクトを毎回生成することで、「前の状態」と「新しい状態」が常に明確に残し、状態の全履歴を追跡可能にすることができる

    Stateとは以下の基準で判断されImmutableで設計する。
    しかしStateでないものはImmutableである必要はない。

# Stateである条件

    1.永続性に関する条件
    - セーブ/ロードの対象になるか
        ゲームを再起動しても復元すべきデータか
        所持アイテムなど
    - シリアライズされる
        JSON/バイナリ等で外部に書き出される可能性があるか
        プレイヤーの進行状況全般
    
    2.観測・購買に関する条件
    - UIが購読(Subscribe)する
        値が変わったらUI更新が必要か
        HP表示、所持金表示など
    - 複数のシステムから参照される
        1箇所のロジック内に閉じていない
        在庫数など(この場合ショップ・インベントリ両方が見る)
    - 「現在の値」に意味がある
        過去の値と比較して差分を取りたいか
        スコア推移、ステータス変化など
    
    3.履歴・デバッグに関する条件
    - 巻き戻し(タイムトラベルデバッグ)の対象にしたい
        バグ調査で「いつ・何が変わったか」を追いたいか
        ゲーム進行に関わる値はほぼ該当
    - 再現性が必要
        同じ操作シーケンスで同じ結果になるべきか
        Reducerが扱うものはほぼ該当
    
    4.ライフサイクルに関する条件
    - フレームを超えて生存する
        1フレームだけのローカル変数ではない
        当たり判定の一時変数などはStateではない
    - 外部に公開される(public)
        他クラス・他層から読み書きされるか
        GameStateのプロパティ群が該当

# Stateでない条件
    以下の条件を"すべて"満たす場合のみMutableを許容する、という非対称な基準にするのが安全
    (1つでもStateの条件に触れたら即Immutable側に倒す)

    1.生存期間がワンショット
    - メソッド呼び出し内、または1フレーム内で生成・破棄される
    2.他から観測されない
    - privateで完全にカプセル化されている。
    - 外部API・UI・セーブデータに一切現れない
    3.再現性が要求されない
    - 内部最適化用のキャッシュ・バッファであり、結果(Stateへの反映)だけが重要
    4.Dispatch/Reducerの外側にある
    - 状態遷移ロジックそのものではなく、計算を高速化するための実装詳細

## 原則2-2:ReducerはPure Function

    同じ入力なら必ず同じ出力になる、予測可能な関数にするために必要
    
    副作用（ログ、音声、通信など）や乱数が混ざると
    1.毎回結果が変わるので検証できず、テストが書けない
    2.バグを再現しようとしても同じ状態を再現できない
    3.責務が混在すると「状態を計算する処理」と「外部に影響を与える処理」が混ざって複雑になる

    これに対してPure Functionにすることで、「この入力を渡せば必ずこの状態になる」と断言できるようになる

    また成否の判定は呼び出し側であるサービス層がDispatchの前に事前チェックする責務を負う

## 原則2-3:Dispatch でのみ状態を変更

    状態変更の入口を一本化して、変更を管理可能にするために必要
    
    直接 _state.Value = newState のように書き換えられると
    1.どこからでも状態を変えられると変更箇所が増えてカオスになる
    2.変更の記録が残らないと何がトリガーで状態が変わったか不明になる
    3.2つのDispatchに複数回に分けると「中間の半端な状態」が一瞬生まれ、それを購読しているUIなどが中途半端な状態で反応してしまう

    これに対してDispatch を唯一の入口にすることで、「状態変更はここだけ」という明確なルールが守れる

## 原則2-4:Side Effectは層外で処理

    Reducerの純粋性を守り、責務を分離するために必要
    
    Reducerの中でUIを更新したり音を鳴らしたりすると
    1.Reducerが特定の環境に依存するとUIManagerやSoundPlayerがないとテストできなくなるなど、変更に弱くなってしまう
    2.再利用できないと別のシーンや環境でReducerを使い回せなくなる
    3.責務がごちゃまぜになると「状態を計算する」と「外部に働きかける」は本質的に別の仕事なのに混同し、双方が密接に絡み合ってしまう

    副作用はApplication/Presentation層で処理する

### State Machineパターン
    State Machineは「限定された状態と、状態間の遷移ルールを定義する」パターン

    その状態でしかやらない処理をその状態のクラスに閉じ込め、完全に責務を独立することが求められる

## 原則3-1:フェーズごとにクラスを分ける

    その状態でしかやらない処理を、その状態のクラスに閉じ込めるために必要
    
    条件分岐（if/else）で書くと
    1.フェーズが増えるたびにif文が増え続けるとコードが肥大化して読みにくい
    2.「この状態のときだけ動く処理」の保証ができないとPausedなのにスコアやタイマーがなぜか動くなどといったバグが起きやすい
    3.フェーズを追加・削除するときに既存コードを壊しやすい

    これに対してクラスに分けることで「PlayingPhaseクラスの中にあるコードは、Playing中しか絶対に実行されない」と構造として保証できるようになる

## 原則3-2:フェーズ間の遷移が明確に定義

    起こりうる遷移だけを許可し、意図しない不正な遷移を構造として防ぐため必要

    遷移が曖昧だと
    1.「Paused中にGameOverになれてしまう」など、意図しない経路でゲームが終わる
    2.どのフェーズからどこへ行けるかがコードを読まないとわからない
    3.新しいフェーズを追加するときに、どこと繋ぐべきか判断できない

    これに対して遷移を明示的に定義することで「このフェーズからはここにしか行けない」という仕様がコードで表現されます。

## 原則3-3:状態遷移はGameMainLoopで管理される
    フェーズの切り替えを一箇所に集約し、全体の流れを把握しやすくするため必要

    各フェーズが自分で次のフェーズを生成・切り替えてしまうと
    1.「今どのフェーズにいるか」を知るために全フェーズのコードを追わなければならない
    2.フェーズ同士が互いを知ることになり、依存関係が複雑になる
    3.遷移のタイミングや条件が各所に散らばって管理できなくなる

    これに対してGameMainLoopが一元管理することで「遷移の全体像はここを見ればわかる」という状態にできる

### Reactive Programming(R3)
    Reactive Programmingは「状態の変更を自動的に伝播させる」パターン
    Storeを変更する側は「誰が見ているか」を知らなくて良く、発行側と受信側が完全に分離される利点もある

    状態の変化を、変化した瞬間に・自動で・必要な場所だけに届けられることが求められる

## 原則4-1:PollingではなくSubscribeで監視している

    変化があったときだけ動けばよいのに、毎フレーム確認するのは無駄であるため必要
    
    Polling（毎フレームif文で確認）の場合
    1.変化がなくても毎フレーム処理が走ることで無駄なCPU負荷が起こる
    2.変化の検知が1フレーム遅れる可能性がある
    3.「前の値を覚えておく変数」が増えてコードが複雑になる

    これに対してStoreの状態変更をSubscribeで監視していれば、「状態が変わった瞬間だけ」自動で通知が来るので効率的

## 原則4-2:購読の解除（Dispose）が明示的に行われているか？
    
    購読したまま放置すると、オブジェクトが破棄されてもメモリに残り続けるから必要

    解除しなければ
    1.GameObjectが破棄されても、Storeがそのオブジェクトへの参照を持ち続けることでメモリリークが起こる
    2.破棄済みオブジェクトのUIを更新しようとしてエラーが起きる
    3.気づかないうちにメモリ使用量が増え続けてパフォーマンスが悪化する
    
    これに対してCompositeDisposableやAddTo(disposable)またはAddTo(cancellationToken)での登録を使うことで、GameObject破棄と同時に購読も自動解除される
    メモリリークが起こっていないかをprofilerで確認する必要がある。

### Dependency Injection(VContainer)
    DI は「オブジェクトの生成と依存関係をコンテナに任せる」パターン

    オブジェクトの生成と依存解決をコンテナに任せることで、コードが環境に依存しなくなることが求められる

## 原則5-1:インターフェース経由で依存する

    実装の詳細を隠すことで、差し替えやテストを可能にするため必要
    また依存するオブジェクトのコンストラクタを知らなくていいという点でも有用

    具体型に直接依存すると
    1.テスト時に本物のPlayerPrefsが動いてしまうことでテストが環境依存になる
    2.「保存先をファイルに変えたい」となったとき、使っている全クラスを修正しなければならない
    3.クラス同士が密接に結びついて、片方を変えるともう片方も壊れやすくなる

    これに対してインターフェース経由にすれば「テスト時はモック、本番はPlayerPrefs」と差し替えが自由にできる

## 原則5-2:シーン固有のものをChildScopeで管理する

    そのシーンでしか使わないオブジェクトを、シーンの生存期間に合わせて管理するため必要
    ライフタイム（Singleton/Scoped/Transient）を一箇所で管理できる点や、シーンをまたいだオブジェクトの共有が安全にできる点で非常に有用

    全てをProjectRootにまとめてしまうと
    1.GameMainシーン用のオブジェクトが、タイトルシーンにいる間もメモリに居座り続ける
    2.シーンをまたいで状態が残ってしまい、2周目プレイ時にバグが起きる
    3.DIコンテナが肥大化して、何がどこに属するか把握しにくくなる
    
    これに対してChildScopeにすることで「そのシーンが終わったらそのScopeも破棄される」というライフサイクルが明確になる

### Event-Driven Architecture(MessagePipe)
    Event-Driven は「層間の結合度を下げるため、イベント発行/購読で通信する」パターン

    層をまたぐ通信をイベントバス経由にすることで、送る側と受け取る側が完全に独立できることが求められる

## 原則6-1:層が直接呼び合わない

    層が直接呼び合うと互いへの依存が生まれ、変更に弱くなるため必要
    また購読を1つ追加するだけで良いため受け取る側を後から増やせる
    
    例えばApplication層がPresentation層を知ってしまえば
    1.「UIのクラス名を変えたらゲームロジックも修正が必要」という事態が起きる
    2.UIを差し替えたい・追加したいときにロジック側も変更しなければならない
    3.テスト時にPresenterがないとApplicationのテストができない

    これに対してイベントを介することで「Application層はイベントを投げるだけ、誰が受け取るかは知らない」という設計になり、層が独立して変更できる

## 原則6-2:双方向通信は禁止
    お互いがお互いに依存すると、どちらから変更すべきか分からなくなるため必要
    
    双方向になると
    1.依存の方向が循環するとA→B→Aの循環依存が生まれてどちらも単独でテストできなくなる
    2.処理の流れを追いにくくなり、そしてイベントがループしてバグを生む可能性がある
    3.どちらが「主」でどちらが「従」かが曖昧になり設計が崩れる
    
    これに対してApplication→Presentationの一方向に統一するなどで、処理の流れが常に追いやすくできる

------------------------------------------------------

#### ディレクトリ構造

Scripts/
├── Domain/
│   ├── GameState/              # Store/State/Reducer(Redux+R3)
│   ├── Input/                  # Command定義
│   ├── Models/                 # Value Objects, DDD型定義
│   └── Rules/                  # ゲームルール
│
├── Application/
│   ├── Contracts/              # interfaceなどを入れる
│   ├── Messages/               # メッセージ型 MessagePipeで用いる
│   ├── Runner/                 # ゲームシステムの進行自体を責務とする UniTaskを用いている
│   └── SaveApplier/            # Save情報の型のデータを現在のデータに反映させることを責務とする
│                               # Saveの内容だがApplicationに置いていてもよい設計にしてある
│
├── Infrastructure/
│   ├── AssetPreloader/         # AssetPreloader
│   ├── Config/                 # SO, MasterData
│   ├── Input/                  # 入力情報を入力コマンドとしてQueueに追加するシステム
│   ├── LifetimeScopes/         # VContainer LifetimeScope + EntryPoint
│   ├── Messaging/              # MessagePipe 配布 + VContainer 登録
│   ├── Platform/               # 実行プラットフォーム依存APIのAdapter群
│   ├── Save/                   # セーブの処理
│   └── SceneTransition/        # シーン遷移システム
│
├── Presentation/
│   ├── Animation/
│   ├── Audio/
│   ├── Debug/                  # Presentationが未実装の状態でその処理を代替する動作確認テストコード 
│   ├── Presenter/              # UIに関する具体的な処理を行う
│   ├── SceneTransition/        # シーン遷移に関するコードとその表示に関するシステム
│   └── View/                   # UnityインスタンスやMonoBehaviourを持つ
│
├── Kernel/
│   ├── Abstractions/           # 抽象化されたものを置く
│   ├── Core/                   # 純粋C#のコードを置く
│   └── Utils/                  # 外部機能に依存した汎用基盤を置く
│       ├── Abstractions/
│       ├── Cysharp/
│       ├── R3/
│       └── Unity/
│
└── Tests/

------------------------------------------------------
### 責務の粒度判定

    分割すべきかの判定基準
    以下のいずれかがYESなら分割を検討する

1. 変更理由が複数あるか？
   例）GameMainExecutorが
   「セーブ仕様変更」と「ゲームループ変更」の
   両方で修正される → 分割候補

2. 単独でテストできるか？
   他のコンポーネントなしにテストできるなら
   分割して単独でテストすべき

3. 別のシーン・別のゲームで再利用できるか？
   YES → 分割してKernelかContractsへ

------------------------------------------------------
### 非同期処理の責務分離

1. Domain層:
    非同期なし（Pure Function のみ）

2. Application層:
    非同期の「順序」だけを制御する
    例）Load → Initialize → Start → Run → Save
    何を非同期でやるかの「実体」は知らない

3. Infrastructure層:
    非同期処理の「実体」を持つ
    例）PlayerPrefsの読み書き、ファイルI/O

4. Presentation層:
    UIアニメーション・フェード等の非同期演出
    イベント待機（await subscriber）

------------------------------------------------------
### テスト戦略

    層ごとのテスト方針

1. Domain層（最重要・最も書きやすい）
    外部依存ゼロなのでそのまま単体テスト可能
    
    【例】
    [Test]
    public void AddScore_正の値_スコアが加算される()
    {
        var state = GameGlobalState.Default();
        var result = GameGlobalStateReducer.AddScore(state, 10);
        Assert.AreEqual(10, result.CurrentScore.Value);
    }

2. Application層
    ISaveService, IEventPublisher などをMockに差し替えてテスト
    「順序が正しく実行されるか」を検証する

    【例】
    [Test]
    public async Task GameMainExecutor_セーブロード順序()
    {
        // Mock 作成（ガイドに記載なし）
        var mockSaveService = Substitute.For<ISaveService>();
        mockSaveService.LoadGameDataAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(GameSaveData.Default()));
        
        var executor = new GameMainExecutor(mockSaveService, ...);
        await executor.StartAsync(CancellationToken.None);
        
        // 呼び出し順序を検証
        Received.InOrder(() => {
            mockSaveService.LoadGameDataAsync(Arg.Any<CancellationToken>());
            // ... 他の処理
        });
    }

3. Infrastructure層
    実際のPlayerPrefsを使う統合テストか
    ファイルI/OをMockに差し替えてテスト

4. Presentation層
    基本的にテスト対象外（Unity依存が強いため）
    必要ならPlayModeテストを使う

    実装済みライブラリ
- NSubstitute
- Test Framework
- FluentAssertions

------------------------------------------------------
### 複数の状態の同期に於けるルール

【例】GameGlobalState と GameMainState の整合性

1. 親子関係を明確にする
    GameGlobalState（ゲーム全体・シーンをまたぐ）
    GameMainState（そのシーン中のみ）

2. 複数のStoreをまたぐ変更は1つのDispatchにまとめる
    1つのReducerで両方を変更せよ
    2回のDispatchに分けると中間状態が生まれるため避けるべきだ

3. どちらのStoreに属すべきか迷ったらこの場合シーンをまたいで保持すべきかで判定する
    YES → GameGlobalState
    NO  → GameMainState

------------------------------------------------------
### エラーハンドリング戦略の詳細

## 層ごとの例外処理の責務

- Domain層:
    例外を投げない
    成否は戻り値で表現する（Result<T>パターン推奨）
    例） public static Result<Score> AddScore(Score current, int points)

- Application層:
    Domainの戻り値（成功/失敗）を判定して進行を制御する
    OperationCanceledExceptionはここでキャッチしてもよい

- Infrastructure層:
    外部リソース操作の例外をキャッチしてResultにラップする
    例） catch(Exception ex) → return Result.Failure(ex)
    そして上位層へResult<T>で返す

- Presentation層:
    失敗結果をユーザーに見せる（エラー/リトライUI表示など）

------------------------------------------------------
### Domain-Driven Clean Architectureの詳細

0) Domain層の責務

    - ゲームのルール（勝敗判定、ステート遷移）
    - 状態管理（Store + Reducer パターン）
    - 純粋なビジネスロジック
    
    Domain層は【最も守るべき層】である

## 実装例（TemplateProject から）

// Game.Domain/GameGlobalState.cs
public sealed record GameGlobalState(
    Score CurrentScore,
    Score HighScore,
    GameState CurrentState)
{
    public static GameGlobalState Default() =>
        new(Score.Zero, Score.Zero, GameState.State.NotStarted);
}

// Game.Domain/Score.cs - ValueObject/純粋データ
public readonly record struct Score(int Value)
{
    public static Score Zero => new(0);
    
    public Score Add(int amount) => new(Value + amount);
}

// Game.Domain/GameMainRule.cs - ゲームルール
public static class GameMainRule
{
    public static bool IsTimeUp(GameMainState state)
        => state.RemainingTime.Value <= 0;
    
    public static bool CanAddScore(GameGlobalState state, int points)
        => points > 0;
}

## 許可される依存

"references": [
    "Game.Kernel",
]

## 禁止事項

❌ Unity型を使用
public class Enemy
{
    private GameObject _model;
}

❌ ファイルI/Oに依存
public class SaveSystem
{
    private void Save()
    {
        PlayerPrefs.SetInt("score", score);
    }
}

❌ UniTask/async/await に依存
    Domain では使わない
public class GameLogic
{
    public async UniTask Execute()
    {
        await SomeAsync();
    }
}

❌ 乱数の具体実装
    この場合IRandomを受け取るべき
public int GetRandomDamage()
{
    return Random.Range(5, 10);
}

## チェックリスト

- using UnityEngine; が ない
- using Cysharp.Threading.Tasks; が ない
- PlayerPrefs, File, WebRequest を使用していない
- 入力 → 出力が決定的（同じ入力なら常に同じ出力）
- テストフレームワーク（NUnit）で単体テスト可能



1) Application層の責務

    - ユースケース（何をするか）
    - ゲームループ・フェーズ遷移
    - Domain層の複数機能を組み合わせる（Orchestration）

    Application層は【進行制御・調停】を行う層である

## 実装例（TemplateProject から）

// Game.Application.Runner/PlayingPhase.cs
public class PlayingPhase : IInGamePhase
{
    private readonly IStore<GameMainState> _gameMainStore;
    private readonly IStore<GameGlobalState> _globalStore;
    private readonly ICommandHandler<GameCommand> _handler;
    private readonly IEventPublisher<GamePauseMessage> _gamePausePublisher;

    public async Task<GameMainLoopResult?> TickAsync(float dt, CancellationToken ct)
    {
        // Domain: ルール判定
        _gameMainStore.Dispatch(GameMainStateReducer.DecreaseRemainingTime(dt));
        
        // Domain: 終了判定
        if (GameMainRule.IsTimeUp(_gameMainStore.CurrentState))
            return GameMainLoopResult.Cleared;
        
        // Application: 進行制御
        while (_input.TryDequeue(out var cmd))
        {
            switch (cmd)
            {
                case GameCommand.Pause:
                    // Domain: 状態遷移
                    _onRequestStateChange?.Invoke(GameState.State.Paused);
                    // Presentation通知: イベント発行
                    await _gamePausePublisher.PublishAsync(
                        new GamePauseMessage(isPausing: true), ct);
                    break;
            }
        }
        
        return null;  // 継続中
    }
}

// Game.Application.Runner/GameMainExecutor.cs - Orchestrator
public sealed class GameMainExecutor
{
    private readonly GameMainLoop _gameMainLoop;
    private readonly ISaveService _saveService;
    private readonly IEventPublisher<GameStartedMessage> _gameStartedPublisher;

    public async UniTask StartAsync(CancellationToken ct)
    {
        // Infrastructure: セーブロード
        var saveData = await _saveService.LoadGameDataAsync(ct);
        
        // Application: 調停・実行順序
        await _saveDataApplier.ApplyGameDataToStoresAsync(saveData);
        await _gameStartedPublisher.PublishAsync(new GameStartedMessage(), ct);
        
        // Domain層のルール実行（GameMainLoop内）
        GameMainLoopResult result = await _gameMainLoop.RunAsync(ct);
        
        // Infrastructure: 結果を永続化
        await _saveService.SaveGameDataAsync(...);
    }
}

## 許可される依存

"references": [
    "Game.Domain", 
        ビジネスロジック呼び出し
    "Game.Application.Contracts",
        インターフェース
    "Game.Kernel",
        汎用部品
- Application.Runnerのみ
    "UniTask",
        非同期制御
]

## 禁止事項

❌ 画面制御をここで決定
    Presentationの責務
public class AttackUseCase
{
    public void Execute()
    {
        _uiManager.ShowAttackAnimation();
    }
}

❌ ゲームルール判定
    Domainの責務
public class BattleUseCase
{
    public void PlayerAttack()
    {
        if (_player.HP <= 0) GameOver();
    }
}

❌ 具体的なセーブシステム選択
    Infrastructure の責務
public class GameExecutor
{
    public void Save()
    {
        PlayerPrefs.SetInt("score", score);
    }
}

## チェックリスト

    Domain層のルール判定を呼び出している
    複数のステップを順番に実行している
    Presentation層のUIコード を呼び出していない
    ファイルI/O, 乱数生成を直接行っていない
    依存が Application → Domain のみ



2) Infrastructure層の責務 【外部リソース・実装】

    - ファイルI/O（セーブ・ロード）
    - 外部資源（乱数、時間、ログ）
    - VContainer（DI）と MessagePipe（イベント）の統合

    Infrastructure層は【外部リソース・実装】を行う層である

## 実装例（TemplateProject から）

// Game.Infrastructure.Save/PlayerPrefsSaveService.cs

public class PlayerPrefsSaveService : ISaveService
{
    public async Task<GameSaveData> LoadGameDataAsync(CancellationToken ct)
    {
        if (ct.IsCancellationRequested) 
            throw new OperationCanceledException(ct);
        
        try
        {
            int savedMajor = PlayerPrefs.GetInt("Version_Major", -1);
            
            if (savedMajor == -1)
            {
                // 初回起動
                await InitializeAsync(ct);
                return GameSaveData.Default();
            }
            
            // マイグレーション処理
            var (result, migratedGame, _) = _saveMigrator.Migrate(
                savedMajor, rawGame, rawSettings);
            
            return migratedGame;
        }
        catch (Exception ex)
        {
            _logger.LogException(ex, "Load failed, returning default");
            return GameSaveData.Default();
        }
    }
}

// Game.Infrastructure/UnityRandomImpl.cs - Domain が要求するインターフェース実装
public class UnityRandomImpl : IRandom
{
    public int Range(int min, int max) 
        => UnityEngine.Random.Range(min, max);  // Unity依存をここに隔離
}

// Game.Infrastructure/UnityGameTime.cs - Time管理
public class UnityGameTime : IGameTime
{
    public float DeltaTime => Time.deltaTime;
    public float Now => Time.time;
}

// Game.Infrastructure.LifetimeScopes/ProjectRootLifetimeScope.cs - DI統合
public class ProjectRootLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // MessagePipe設定
        var options = builder.RegisterMessagePipe();
        builder.RegisterEvent<GameStartedMessage>(options);
        
        // Domain層登録
        builder.Register<Store<GameGlobalState>>(Lifetime.Singleton)
            .WithParameter(GameGlobalState.Default);
        
        // Infrastructure: 実装登録
        builder.Register<IRandom, UnityRandomImpl>(Lifetime.Singleton);
        builder.Register<IGameTime, UnityGameTime>(Lifetime.Singleton);
        builder.Register<ISaveService, PlayerPrefsSaveService>(Lifetime.Singleton);
        
        // Presentation層登録
        builder.RegisterComponent(bgmPlayer);
    }
}

## 許可される依存

"references": [
    "Game.Domain",
        状態取得
    "Game.Application.Contracts",
        インターフェース実装
    "Game.Kernel",
        抽象化

    "VContainer",
        DI（ここだけ）
    "MessagePipe",
        イベント（ここだけ）

    "UnityEngine",
        Unity機能
    "UniTask"
        非同期処理
]

## 禁止事項

❌ ビジネスロジック、そのサービスや業務で何をどう処理するかを含める
    Domain の責務
public class SaveService
{
    public void Save()
    {
        if (player.HP <= 0) return;
    }
}

❌ UI制御
    Presentation の責務
public class AssetLoader
{
    public void Load()
    {
        uiManager.ShowLoadingScreen();
    }
}

## チェックリスト

    外部リソース（ファイル、API、乱数）を操作している
    Domain層のインターフェースを実装している
    ビジネスロジックを含んでいない
    VContainer, MessagePipe はこの層のみ



3) Presentation層の責務 【見た目・音・演出】

    - UI（Text, Button, HUD）
    - 音・アニメーション・カメラ・フェード
    - Store購読 → UI反映

    Presentation層は【見た目・音・演出】を行う層である

## 実装例（TemplateProject から）

// Game.Presentation/GameMainPresenter.cs
public class GameMainPresenter : IAsyncStartable
{
    private readonly IAsyncSubscriber<GameStartedMessage> _gameStartedSubscriber;
    private readonly IAsyncSubscriber<GamePauseMessage> _gamePauseSubscriber;
    private readonly Store<GameGlobalState> _globalStore;

    public void Initialize()
    {
        // Application層のイベント購読（単方向）
        _gameStartedSubscriber.Subscribe(OnGameStartedAsync);
        _gamePauseSubscriber.Subscribe(OnGamePausedAsync);
    }

    private UniTask OnGameStartedAsync(GameStartedMessage msg, CancellationToken ct)
    {
        // Presentation: 見た目制御
        _bgmPlayer.PlayBGM(_bgmSO.bgmClips[0]);
        _commandBinder.Bind();
        return UniTask.CompletedTask;
    }

    private UniTask OnGamePausedAsync(GamePauseMessage msg, CancellationToken ct)
    {
        if (msg.IsPausing)
        {
            _gameMainUIInstance.pauseWindow.SetActive(true);
            _gameMainUIInstance.pauseButton.gameObject.SetActive(false);
        }
        else
        {
            _gameMainUIInstance.pauseWindow.SetActive(false);
            _gameMainUIInstance.pauseButton.gameObject.SetActive(true);
        }
        return UniTask.CompletedTask;
    }
}

// Game.Presentation/AudioSettingsPresenter.cs - Store購読 → UI反映
public class AudioSettingsPresenter : IAsyncStartable
{
    private readonly Store<GameSettingState> _settingState;

    public async UniTask StartAsync(CancellationToken ct)
    {
        // Domain: セーブロード
        var save = await _saveService.LoadSettingsDataAsync(ct);
        
        // Application: 初期化
        _settingState.Dispatch(GameSettingStateReducer.SetBGMVolume(new AudioVolume(save.BGMVolume)));
        
        // Presentation: Store購読 → UI反映
        _settingState.State.Subscribe(state =>
        {
            _audioMixer.SetFloat("BGM", ConvertVolume.PercentToDecibel(state.BGMVolume.Value));
        }).AddTo(_disposables);
    }
}

## 許可される依存

"references": [
    "Game.Domain",
        状態読み取り
    "Game.Application.Contracts",
        イベント購読
    "Game.Kernel",
        汎用部品
    "UnityEngine",
        UI/AudioClip/など
    "UniTask",
        非同期処理
]

## 禁止事項
❌ ゲームルール判定
    Domainの責務
public class UIManager
{
    public void ShowGameOver()
    {
        if (player.HP <= 0)
            ShowGameOverScreen();
    }
}

❌ ファイルI/O
    Infrastructureの責務
public class SettingsUI
{
    public void Save()
    {
        PlayerPrefs.SetFloat("bgm", volume);
    }
}

❌ 進行制御の決定
    Application の責務
public class Button : MonoBehaviour
{
    public void OnClick()
    {
        _gameLoop.Start();
    }
}

## チェックリスト

    GameObject, MonoBehaviour を使用している
    Store購読 → UI更新の流れがある
    ゲームルール判定を含んでいない
    ファイルI/O, ネット通信を直接行っていない
    イベント発行側ではなく購読側

4) Kernel層の責務 【汎用部品・抽象化】

    - どの層でも再利用できる小物
    - ゲーム固有でない抽象インターフェース
    - ユーティリティ

    Kernel層は【汎用部品・抽象化】を行う層である

## 実装例（TemplateProject から）

// Game.Kernel/IRandom.cs - 抽象化
namespace Game.Kernel
{
    public interface IRandom
    {
        int Range(int min, int max);
    }
}

// Game.Kernel/IGameTime.cs - 時間抽象化
public interface IGameTime
{
    float DeltaTime { get; }
    float Now { get; }
}

// Game.Kernel/ObjectPool.cs - 高性能リソース管理
public sealed class ObjectPool<T> : IDisposable where T : class
{
    private readonly Queue<T> _available;
    private readonly HashSet<T> _active;
    
    public T Get()
    {
        if (_available.Count > 0)
            return _available.Dequeue();
        return _factory();
    }
    
    public void Return(T obj)
    {
        if (_active.Remove(obj))
            _available.Enqueue(obj);
    }
}

// Game.Kernel.Utils.R3/Store.cs - 汎用状態管理
public sealed class Store<T> : IStore<T>, IDisposable
{
    private readonly ReactiveProperty<T> _state;
    
    public void Dispatch(Func<T, T> reducer)
    {
        _state.Value = reducer(_state.Value);
    }
}

## 許可される依存

"references": [
    "UniTask",
        条件付き（Kernel.Utils.Cysharp のみ）
    "R3",
        条件付き（Kernel.Utils.R3 のみ）
]

    最上位 Kernel.asmdef は ゼロ依存 が理想

## 禁止事項

❌ ゲーム固有ロジック
    Domainの責務
public class GameUtilities
{
    public static bool IsGameOver(Character player)
    {
        return player.HP <= 0;
    }
}

❌ Unity依存
    Infrastructureの責務
public class EventBus
{
    public void Publish()
    {
        var go = new GameObject();
    }
}

## チェックリスト

    他のゲームでも使用できるか？
    ゲーム固有ルールに依存していないか？
    複数の層から使用されているか？

### グレーゾーン判定フロー
Q1: ゲーム固有のビジネスロジックか？
    ├─ YES → Q2へ
    └─ NO  → Q3へ

Q2: UnityやファイルI/Oに依存していないか？
    ├─ YES → Domain層
    └─ NO  → Infrastructure層でラップし、インターフェースをDomainに置く

Q3: 複数の層で再利用できる汎用部品か？
    ├─ YES → Kernel層
    └─ NO  → Q4へ

Q4: 複数ステップの順序制御・調停か？
    ├─ YES → Application層
    └─ NO  → Q5へ

Q5: 外部リソース（ファイル・乱数・時間）の操作か？
    ├─ YES → Infrastructure層
    └─ NO  → Presentation層

------------------------------------------------------
### その他詳細
## GameStateとGameMainLoopResultの役割の違い

    GameState.State:ループ内部のフェーズ切り替え（Playing ⇔ Paused）
                    GameMainLoop の中だけで使われる「内部状態」

    GameMainLoopResult :ループの「出口の型」
                        GameMainLoop → GameMainExecutor → GameFinishedMessage
                        → Presentation へ渡す「終了理由」

## デバッグ支援
Presentation/Debug/README.md を参照。

## 未実装システム

    SonarQube
    CodeCracker
    Pre-commit Hook
    これらは過剰であるため実装しない