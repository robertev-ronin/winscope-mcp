using System.Text.Json;
using WinScope.Core.Models;

namespace WinScope.Cli;

internal static class OutputFormatter
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public static string Format(object value, string? format)
    {
        return (format ?? "table").ToLowerInvariant() switch
        {
            "json" => JsonSerializer.Serialize(value, JsonOptions),
            "markdown" or "md" => ToMarkdown(value),
            _ => ToTable(value)
        };
    }

    private static string ToTable(object value)
    {
        return value switch
        {
            IReadOnlyList<ToolLocation> tools => string.Join(
                Environment.NewLine,
                new[] { "Tool          Found  Source                 Path" }.Concat(
                    tools.Select(static tool =>
                        $"{tool.ToolName,-13} {tool.Found,-5} {tool.Source,-22} {tool.Path ?? "-"}"))),
            IReadOnlyList<ToolVerificationResult> verification => string.Join(
                Environment.NewLine,
                new[] { "Tool          Found  Runnable  Status      Path" }.Concat(
                    verification.Select(static tool =>
                        $"{tool.ToolName,-13} {tool.Found,-5} {tool.Runnable,-8} {tool.Status,-11} {tool.Path ?? "-"}"))),
            FileLockResult fileLock => fileLock.Owners.Count == 0
                ? $"No lock owners found for {fileLock.Path}"
                : string.Join(
                    Environment.NewLine,
                    new[] { $"Lock owners for {fileLock.Path}", "Process                  PID       Type       Handle" }.Concat(
                        fileLock.Owners.Select(static owner =>
                            $"{owner.ProcessName,-24} {owner.ProcessId?.ToString() ?? "-",-9} {owner.Type ?? "-",-10} {owner.Handle ?? "-"}"))),
            SignatureCheckResult sig => string.Join(
                Environment.NewLine,
                $"Path:        {sig.Path}",
                $"Verified:    {sig.Verified ?? "-"}",
                $"Publisher:   {sig.Publisher ?? "-"}",
                $"Company:     {sig.Company ?? "-"}",
                $"Description: {sig.Description ?? "-"}"),
            NetworkConnectionResult tcp => tcp.Connections.Count == 0
                ? "No TCP/UDP connections matched."
                : string.Join(
                    Environment.NewLine,
                    new[] { "Proto  Local                         Remote                        State          PID       Process" }.Concat(
                        tcp.Connections.Select(static row =>
                            $"{row.Protocol,-6} {row.LocalAddress,-29} {row.RemoteAddress,-29} {row.State,-14} {row.ProcessId?.ToString() ?? "-",-9} {row.ProcessName ?? "-"}"))),
            _ => JsonSerializer.Serialize(value, JsonOptions)
        };
    }

    private static string ToMarkdown(object value)
    {
        return value switch
        {
            FileLockResult fileLock => "## File Lock Owners" + Environment.NewLine + Environment.NewLine +
                                       $"Path: `{fileLock.Path}`" + Environment.NewLine + Environment.NewLine +
                                       (fileLock.Owners.Count == 0
                                           ? "No lock owners found."
                                           : string.Join(
                                               Environment.NewLine,
                                               new[] { "| Process | PID | Type | Handle |", "| --- | ---: | --- | --- |" }.Concat(
                                                   fileLock.Owners.Select(static owner =>
                                                       $"| {owner.ProcessName} | {owner.ProcessId?.ToString() ?? "-"} | {owner.Type ?? "-"} | {owner.Handle ?? "-"} |")))),
            SignatureCheckResult sig => "## Signature Check" + Environment.NewLine + Environment.NewLine +
                                        $"Path: `{sig.Path}`" + Environment.NewLine + Environment.NewLine +
                                        $"- Verified: {sig.Verified ?? "-"}{Environment.NewLine}" +
                                        $"- Publisher: {sig.Publisher ?? "-"}{Environment.NewLine}" +
                                        $"- Company: {sig.Company ?? "-"}{Environment.NewLine}" +
                                        $"- Description: {sig.Description ?? "-"}",
            NetworkConnectionResult tcp => "## TCP Connections" + Environment.NewLine + Environment.NewLine +
                                           (tcp.Connections.Count == 0
                                               ? "No TCP/UDP connections matched."
                                               : string.Join(
                                                   Environment.NewLine,
                                                   new[] { "| Proto | Local | Remote | State | PID | Process |", "| --- | --- | --- | --- | ---: | --- |" }.Concat(
                                                       tcp.Connections.Select(static row =>
                                                           $"| {row.Protocol} | {row.LocalAddress} | {row.RemoteAddress} | {row.State} | {row.ProcessId?.ToString() ?? "-"} | {row.ProcessName ?? "-"} |")))),
            _ => $"```json{Environment.NewLine}{JsonSerializer.Serialize(value, JsonOptions)}{Environment.NewLine}```"
        };
    }
}
