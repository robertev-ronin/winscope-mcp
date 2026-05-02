using System.Text.Json;
using WinScope.Core.Config;

namespace WinScope.Core.Security;

public sealed class AuditLogger
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly Func<Task<WinScopeConfig>> _configFactory;

    public AuditLogger(Func<Task<WinScopeConfig>> configFactory)
    {
        _configFactory = configFactory;
    }

    public async Task WriteAsync(
        string source,
        string operation,
        string target,
        bool success,
        string status,
        CancellationToken cancellationToken = default)
    {
        var config = await _configFactory().ConfigureAwait(false);
        Directory.CreateDirectory(config.AuditLogDirectory);

        var path = Path.Combine(config.AuditLogDirectory, $"audit-{DateTimeOffset.UtcNow:yyyyMMdd}.jsonl");
        var entry = new
        {
            timestampUtc = DateTimeOffset.UtcNow,
            source,
            operation,
            target,
            success,
            status
        };

        var json = JsonSerializer.Serialize(entry, JsonOptions);
        await File.AppendAllTextAsync(path, json + Environment.NewLine, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<string>> TailAsync(int lines, CancellationToken cancellationToken = default)
    {
        var config = await _configFactory().ConfigureAwait(false);
        var path = Path.Combine(config.AuditLogDirectory, $"audit-{DateTimeOffset.UtcNow:yyyyMMdd}.jsonl");
        if (!File.Exists(path))
        {
            return [];
        }

        var allLines = await File.ReadAllLinesAsync(path, cancellationToken).ConfigureAwait(false);
        return allLines.TakeLast(Math.Max(1, lines)).ToArray();
    }
}
