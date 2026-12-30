#nullable enable
namespace Game.Kernel.Utils.Cysharp
{
    /// <summary>
    /// コマンド処理の結果。値を返さない処理（状態変更系）専用
    /// </summary>
    public readonly struct CommandResult
    {
        public bool IsSuccess { get; }
        public string? Reason { get; }
        public CommandResultCode Code { get; }

        private CommandResult(bool isSuccess, string? reason, CommandResultCode code)
        {
            IsSuccess = isSuccess;
            Reason = reason;
            Code = code;
        }

        public static CommandResult Success { get; } =
            new(true, null, CommandResultCode.None);

        public static CommandResult Fail(string? reason = null, CommandResultCode code = CommandResultCode.Unknown)
            => new(false, reason, code);

        public static implicit operator bool(CommandResult result) => result.IsSuccess;

        public override string ToString()
            => IsSuccess ? "Success" : $"Fail(Code={Code}, Reason={Reason ?? "none"})";
    }

    /// <summary>
    /// ドメイン非依存の汎用失敗コード。
    /// ゲーム固有の細かい理由は Reason(string) で表現する。
    /// </summary>
    public enum CommandResultCode
    {
        /// <summary>エラーなし</summary>
        None = 0,
        /// <summary>原因を特定できない不明なエラー</summary>
        Unknown,
        /// <summary>コマンドに渡された引数が不正</summary>
        InvalidArgument,
        /// <summary>引数は正しいが、ルールや状態の検証に失敗した</summary>
        ValidationFailed,
        /// <summary>指定された対象が存在しない</summary>
        NotFound,
        /// <summary>現在の状態と競合して処理を実行できない</summary>
        Conflict,
        /// <summary>実行する権限がない</summary>
        Unauthorized,
    }
}