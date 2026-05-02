using WinScope.Core.Config;
using WinScope.Core.Execution;
using WinScope.Core.Models;
using WinScope.Core.Security;

namespace WinScope.Core.Sysinternals;

public sealed class HandleWrapper
{
    private readonly SysinternalsLocator _locator;
    private readonly ProcessRunner _runner;
    private readonly HandleOutputParser _parser = new();

    public HandleWrapper(SysinternalsLocator locator, ProcessRunner runner)
    {
        _locator = locator;
        _runner = runner;
    }

    public async Task<FileLockResult> FindFileLockOwnerAsync(
        string path,
        WinScopeConfig config,
        CancellationToken cancellationToken = default)
    {
        var targetPath = PathGuard.RequireExistingPath(path);
        var handle = _locator.Locate("handle.exe", config);
        if (!handle.Found || handle.Path is null)
        {
            throw new FileNotFoundException("handle.exe was not found. Set SysinternalsPath or WINSCOPE_SYSINTERNALS_PATH.");
        }

        var execution = await _runner.RunAsync(
                handle.Path,
                ["-nobanner", "-accepteula", targetPath],
                new ProcessRunOptions(
                    TimeSpan.FromSeconds(config.Policy.MaxExecutionSeconds),
                    config.Policy.MaxOutputBytes),
                cancellationToken)
            .ConfigureAwait(false);

        return new FileLockResult(targetPath, _parser.Parse(execution.StandardOutput), execution.StandardOutput, execution);
    }
}
