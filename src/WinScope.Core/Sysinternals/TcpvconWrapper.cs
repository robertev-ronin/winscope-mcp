using WinScope.Core.Config;
using WinScope.Core.Execution;
using WinScope.Core.Models;

namespace WinScope.Core.Sysinternals;

public sealed class TcpvconWrapper
{
    private readonly SysinternalsLocator _locator;
    private readonly ProcessRunner _runner;
    private readonly TcpvconOutputParser _parser = new();

    public TcpvconWrapper(SysinternalsLocator locator, ProcessRunner runner)
    {
        _locator = locator;
        _runner = runner;
    }

    public async Task<NetworkConnectionResult> ListConnectionsAsync(
        string? processFilter,
        WinScopeConfig config,
        CancellationToken cancellationToken = default)
    {
        var tcpvcon = _locator.Locate("tcpvcon.exe", config);
        if (!tcpvcon.Found || tcpvcon.Path is null)
        {
            throw new FileNotFoundException("tcpvcon.exe was not found. Set SysinternalsPath or WINSCOPE_SYSINTERNALS_PATH.");
        }

        var execution = await _runner.RunAsync(
                tcpvcon.Path,
                ["-nobanner", "-accepteula", "-a"],
                new ProcessRunOptions(
                    TimeSpan.FromSeconds(config.Policy.MaxExecutionSeconds),
                    config.Policy.MaxOutputBytes),
                cancellationToken)
            .ConfigureAwait(false);

        return new NetworkConnectionResult(
            processFilter,
            _parser.Parse(execution.StandardOutput, processFilter),
            execution.StandardOutput,
            execution);
    }
}
