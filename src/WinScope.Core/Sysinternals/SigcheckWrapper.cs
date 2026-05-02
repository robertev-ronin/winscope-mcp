using WinScope.Core.Config;
using WinScope.Core.Execution;
using WinScope.Core.Models;
using WinScope.Core.Security;

namespace WinScope.Core.Sysinternals;

public sealed class SigcheckWrapper
{
    private readonly SysinternalsLocator _locator;
    private readonly ProcessRunner _runner;
    private readonly SignatureOutputParser _parser = new();

    public SigcheckWrapper(SysinternalsLocator locator, ProcessRunner runner)
    {
        _locator = locator;
        _runner = runner;
    }

    public async Task<SignatureCheckResult> CheckSignatureAsync(
        string path,
        WinScopeConfig config,
        CancellationToken cancellationToken = default)
    {
        var targetPath = PathGuard.RequireExistingPath(path);
        var sigcheck = _locator.Locate("sigcheck.exe", config);
        if (!sigcheck.Found || sigcheck.Path is null)
        {
            throw new FileNotFoundException("sigcheck.exe was not found. Set SysinternalsPath or WINSCOPE_SYSINTERNALS_PATH.");
        }

        var execution = await _runner.RunAsync(
                sigcheck.Path,
                ["-nobanner", "-accepteula", "-m", targetPath],
                new ProcessRunOptions(
                    TimeSpan.FromSeconds(config.Policy.MaxExecutionSeconds),
                    config.Policy.MaxOutputBytes),
                cancellationToken)
            .ConfigureAwait(false);

        return _parser.CreateResult(targetPath, execution.StandardOutput, execution);
    }
}
