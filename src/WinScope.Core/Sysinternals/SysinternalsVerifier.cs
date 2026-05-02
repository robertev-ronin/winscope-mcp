using WinScope.Core.Config;
using WinScope.Core.Execution;
using WinScope.Core.Models;

namespace WinScope.Core.Sysinternals;

public sealed class SysinternalsVerifier
{
    private readonly SysinternalsLocator _locator;
    private readonly ProcessRunner _runner;

    public SysinternalsVerifier(SysinternalsLocator locator, ProcessRunner runner)
    {
        _locator = locator;
        _runner = runner;
    }

    public async Task<IReadOnlyList<ToolVerificationResult>> VerifyAsync(
        WinScopeConfig config,
        CancellationToken cancellationToken = default)
    {
        var results = new List<ToolVerificationResult>();
        foreach (var location in _locator.LocateAll(config))
        {
            if (!location.Found || location.Path is null)
            {
                results.Add(new ToolVerificationResult(location.ToolName, false, false, null, "Missing", null));
                continue;
            }

            var execution = await _runner.RunAsync(
                    location.Path,
                    ["-nobanner", "-accepteula"],
                    new ProcessRunOptions(TimeSpan.FromSeconds(8), config.Policy.MaxOutputBytes),
                    cancellationToken)
                .ConfigureAwait(false);

            var output = string.Join(Environment.NewLine, execution.StandardOutput, execution.StandardError).Trim();
            results.Add(new ToolVerificationResult(
                location.ToolName,
                true,
                !execution.TimedOut && execution.ExitCode is 0 or 1,
                location.Path,
                execution.TimedOut ? "Timed out" : $"Exit {execution.ExitCode}",
                TryExtractVersion(output)));
        }

        return results;
    }

    private static string? TryExtractVersion(string output)
        => output.SplitLines().FirstOrDefault(static line =>
            line.Contains("v", StringComparison.OrdinalIgnoreCase) &&
            line.Any(char.IsDigit));
}
