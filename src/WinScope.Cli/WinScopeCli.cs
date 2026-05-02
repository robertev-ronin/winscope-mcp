using System.Text.Json;
using WinScope.Core;
using WinScope.Core.Config;
using WinScope.Core.Execution;
using WinScope.Core.Security;
using WinScope.Core.Sysinternals;
using WinScope.Mcp;

namespace WinScope.Cli;

public sealed class WinScopeCli
{
    private readonly TextWriter _out;
    private readonly TextWriter _error;

    public WinScopeCli(TextWriter? output = null, TextWriter? error = null)
    {
        _out = output ?? Console.Out;
        _error = error ?? Console.Error;
    }

    public async Task<int> RunAsync(string[] args, CancellationToken cancellationToken = default)
    {
        try
        {
            if (args.Length == 0 || args[0] is "-h" or "--help" or "help")
            {
                await PrintHelpAsync().ConfigureAwait(false);
                return 0;
            }

            var command = args[0].ToLowerInvariant();
            var cliArgs = new CliArgs(args.Skip(1).ToArray());
            return command switch
            {
                "doctor" => await DoctorAsync(cliArgs, cancellationToken).ConfigureAwait(false),
                "tools" => await ToolsAsync(cliArgs, cancellationToken).ConfigureAwait(false),
                "config" => await ConfigAsync(cliArgs, cancellationToken).ConfigureAwait(false),
                "diag" => await DiagAsync(cliArgs, cancellationToken).ConfigureAwait(false),
                "report" => await ReportAsync(cliArgs, cancellationToken).ConfigureAwait(false),
                "audit" => await AuditAsync(cliArgs, cancellationToken).ConfigureAwait(false),
                "mcp" => await McpServerHost.RunAsync(cancellationToken).ConfigureAwait(false),
                _ => await UnknownAsync(command).ConfigureAwait(false)
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await _error.WriteLineAsync($"winscope: {ex.Message}").ConfigureAwait(false);
            return 1;
        }
    }

    private async Task<int> DoctorAsync(CliArgs args, CancellationToken cancellationToken)
    {
        var manager = new ConfigManager(args.Value("--config"));
        var config = await manager.LoadOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        var locator = new SysinternalsLocator();
        var tools = locator.LocateAll(config);
        var missing = tools.Count(static tool => !tool.Found);

        await _out.WriteLineAsync("WinScope MCP doctor").ConfigureAwait(false);
        await _out.WriteLineAsync($"Config: {manager.ConfigPath}").ConfigureAwait(false);
        await _out.WriteLineAsync($"Policy: {config.Policy.Mode}, timeout {config.Policy.MaxExecutionSeconds}s, max output {config.Policy.MaxOutputBytes:N0} bytes").ConfigureAwait(false);
        await _out.WriteLineAsync(OutputFormatter.Format(tools, args.Value("--format"))).ConfigureAwait(false);
        await _out.WriteLineAsync(missing == 0
            ? "Status: ready"
            : "Status: install Sysinternals or set WINSCOPE_SYSINTERNALS_PATH.").ConfigureAwait(false);
        return missing == 0 ? 0 : 2;
    }

    private async Task<int> ToolsAsync(CliArgs args, CancellationToken cancellationToken)
    {
        var positionals = args.Positionals();
        var subcommand = positionals.Count == 0 ? "list" : positionals[0].ToLowerInvariant();
        var manager = new ConfigManager(args.Value("--config"));
        var config = await manager.LoadOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        var locator = new SysinternalsLocator();

        switch (subcommand)
        {
            case "list":
            case "locate":
                await _out.WriteLineAsync(OutputFormatter.Format(locator.LocateAll(config), args.Value("--format"))).ConfigureAwait(false);
                return 0;
            case "verify":
                var verifier = new SysinternalsVerifier(locator, new ProcessRunner());
                var result = await verifier.VerifyAsync(config, cancellationToken).ConfigureAwait(false);
                await _out.WriteLineAsync(OutputFormatter.Format(result, args.Value("--format"))).ConfigureAwait(false);
                return result.All(static tool => tool.Runnable) ? 0 : 2;
            default:
                throw new ArgumentException("Use: winscope tools list|locate|verify");
        }
    }

    private async Task<int> ConfigAsync(CliArgs args, CancellationToken cancellationToken)
    {
        var positionals = args.Positionals();
        var subcommand = positionals.Count == 0 ? "show" : positionals[0].ToLowerInvariant();
        var manager = new ConfigManager(args.Value("--config"));
        switch (subcommand)
        {
            case "init":
                await manager.EnsureExistsAsync(cancellationToken).ConfigureAwait(false);
                await _out.WriteLineAsync($"Config initialized: {manager.ConfigPath}").ConfigureAwait(false);
                return 0;
            case "show":
                var config = await manager.LoadOrDefaultAsync(cancellationToken).ConfigureAwait(false);
                await _out.WriteLineAsync(JsonSerializer.Serialize(config, new JsonSerializerOptions(JsonSerializerDefaults.Web)
                {
                    WriteIndented = true
                })).ConfigureAwait(false);
                return 0;
            default:
                throw new ArgumentException("Use: winscope config init|show");
        }
    }

    private async Task<int> DiagAsync(CliArgs args, CancellationToken cancellationToken)
    {
        var positionals = args.Positionals();
        if (positionals.Count == 0)
        {
            throw new ArgumentException("Use: winscope diag file-lock|signature|tcp ...");
        }

        var manager = new ConfigManager(args.Value("--config"));
        var service = new DiagnosticService(manager);
        var subcommand = positionals[0].ToLowerInvariant();
        var format = args.Value("--format");

        switch (subcommand)
        {
            case "file-lock":
                RequirePositionals(positionals, 2, "winscope diag file-lock <path>");
                await _out.WriteLineAsync(OutputFormatter.Format(
                    await service.FindFileLockOwnerAsync(positionals[1], "cli", cancellationToken).ConfigureAwait(false),
                    format)).ConfigureAwait(false);
                return 0;
            case "signature":
                RequirePositionals(positionals, 2, "winscope diag signature <path>");
                await _out.WriteLineAsync(OutputFormatter.Format(
                    await service.CheckSignatureAsync(positionals[1], "cli", cancellationToken).ConfigureAwait(false),
                    format)).ConfigureAwait(false);
                return 0;
            case "tcp":
                var filter = positionals.Count >= 2 ? positionals[1] : null;
                await _out.WriteLineAsync(OutputFormatter.Format(
                    await service.ListTcpConnectionsAsync(filter, "cli", cancellationToken).ConfigureAwait(false),
                    format)).ConfigureAwait(false);
                return 0;
            default:
                throw new ArgumentException("Use: winscope diag file-lock|signature|tcp ...");
        }
    }

    private async Task<int> ReportAsync(CliArgs args, CancellationToken cancellationToken)
    {
        var positionals = args.Positionals();
        var subcommand = positionals.Count == 0 ? "devbox" : positionals[0].ToLowerInvariant();
        if (subcommand != "devbox")
        {
            throw new ArgumentException("Use: winscope report devbox");
        }

        var manager = new ConfigManager(args.Value("--config"));
        var config = await manager.LoadOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        var tools = new SysinternalsLocator().LocateAll(config);
        var report = new
        {
            generatedUtc = DateTimeOffset.UtcNow,
            os = Environment.OSVersion.ToString(),
            machine = Environment.MachineName,
            user = Environment.UserName,
            tools
        };

        var output = OutputFormatter.Format(report, args.Value("--format") ?? "markdown");
        var outputPath = args.Value("--output");
        if (!string.IsNullOrWhiteSpace(outputPath))
        {
            await File.WriteAllTextAsync(outputPath, output, cancellationToken).ConfigureAwait(false);
            await _out.WriteLineAsync($"Report written: {outputPath}").ConfigureAwait(false);
        }
        else
        {
            await _out.WriteLineAsync(output).ConfigureAwait(false);
        }

        return 0;
    }

    private async Task<int> AuditAsync(CliArgs args, CancellationToken cancellationToken)
    {
        var positionals = args.Positionals();
        var subcommand = positionals.Count == 0 ? "tail" : positionals[0].ToLowerInvariant();
        if (subcommand != "tail")
        {
            throw new ArgumentException("Use: winscope audit tail [--lines 20]");
        }

        var manager = new ConfigManager(args.Value("--config"));
        var logger = new AuditLogger(() => manager.LoadOrDefaultAsync());
        foreach (var line in await logger.TailAsync(args.IntValue("--lines", 20), cancellationToken).ConfigureAwait(false))
        {
            await _out.WriteLineAsync(line).ConfigureAwait(false);
        }

        return 0;
    }

    private async Task PrintHelpAsync()
    {
        await _out.WriteLineAsync("""
WinScope MCP - Safe Windows diagnostics for AI agents.

Usage:
  winscope doctor [--format table|json|markdown]
  winscope tools list|locate|verify [--format table|json]
  winscope config init|show
  winscope diag file-lock <path> [--format table|json|markdown]
  winscope diag signature <path> [--format table|json|markdown]
  winscope diag tcp [name-or-pid] [--format table|json|markdown]
  winscope report devbox [--format markdown|json] [--output <path>]
  winscope audit tail [--lines 20]
  winscope mcp

Safety defaults:
  typed Sysinternals wrappers only, no arbitrary shell, read-only by default,
  local audit log, secret redaction, and bounded timeout/output.
""").ConfigureAwait(false);
    }

    private async Task<int> UnknownAsync(string command)
    {
        await _error.WriteLineAsync($"Unknown command '{command}'. Use winscope --help.").ConfigureAwait(false);
        return 1;
    }

    private static void RequirePositionals(IReadOnlyList<string> positionals, int count, string usage)
    {
        if (positionals.Count < count)
        {
            throw new ArgumentException($"Use: {usage}");
        }
    }
}
