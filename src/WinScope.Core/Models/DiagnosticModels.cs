using WinScope.Core.Execution;

namespace WinScope.Core.Models;

public sealed record ToolLocation(string ToolName, string? Path, bool Found, string Source);

public sealed record ToolVerificationResult(
    string ToolName,
    bool Found,
    bool Runnable,
    string? Path,
    string Status,
    string? Version);

public sealed record FileLockOwner(
    string ProcessName,
    int? ProcessId,
    string? Handle,
    string? Type,
    string RawLine);

public sealed record FileLockResult(
    string Path,
    IReadOnlyList<FileLockOwner> Owners,
    string RawOutput,
    ExecutionResult Execution);

public sealed record SignatureCheckResult(
    string Path,
    string? Verified,
    string? Publisher,
    string? Company,
    string? Description,
    string RawOutput,
    ExecutionResult Execution);

public sealed record NetworkConnectionResult(
    string? ProcessFilter,
    IReadOnlyList<NetworkConnectionEntry> Connections,
    string RawOutput,
    ExecutionResult Execution);

public sealed record NetworkConnectionEntry(
    string Protocol,
    string LocalAddress,
    string RemoteAddress,
    string State,
    int? ProcessId,
    string? ProcessName,
    string RawLine);
