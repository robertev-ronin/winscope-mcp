namespace WinScope.Core.Execution;

public sealed record ExecutionResult(
    string FileName,
    IReadOnlyList<string> Arguments,
    int ExitCode,
    string StandardOutput,
    string StandardError,
    bool TimedOut,
    bool OutputTruncated,
    TimeSpan Elapsed);

public sealed record ProcessRunOptions(
    TimeSpan Timeout,
    int MaxOutputBytes,
    string? WorkingDirectory = null);
