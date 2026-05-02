using System.Diagnostics;
using System.Text;

namespace WinScope.Core.Execution;

public sealed class ProcessRunner
{
    private readonly CommandPolicy _policy;

    public ProcessRunner(CommandPolicy? policy = null)
    {
        _policy = policy ?? new CommandPolicy();
    }

    public async Task<ExecutionResult> RunAsync(
        string fileName,
        IEnumerable<string> arguments,
        ProcessRunOptions options,
        CancellationToken cancellationToken = default)
    {
        _policy.EnsureAllowedTool(fileName);

        var argumentList = arguments.ToArray();
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        if (!string.IsNullOrWhiteSpace(options.WorkingDirectory))
        {
            startInfo.WorkingDirectory = options.WorkingDirectory;
        }

        foreach (var argument in argumentList)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };
        var started = process.Start();
        if (!started)
        {
            throw new InvalidOperationException($"Failed to start '{fileName}'.");
        }

        var stopwatch = Stopwatch.StartNew();
        var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(options.Timeout);

        var timedOut = false;
        try
        {
            await process.WaitForExitAsync(timeoutCts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            timedOut = true;
            TryKill(process);
        }

        var output = await ReadCompletedOrEmptyAsync(outputTask).ConfigureAwait(false);
        var error = await ReadCompletedOrEmptyAsync(errorTask).ConfigureAwait(false);
        stopwatch.Stop();

        var truncated = false;
        output = LimitUtf8(output, options.MaxOutputBytes, ref truncated);
        error = LimitUtf8(error, options.MaxOutputBytes, ref truncated);

        var exitCode = timedOut ? -1 : process.ExitCode;
        return new ExecutionResult(
            fileName,
            argumentList,
            exitCode,
            output,
            error,
            timedOut,
            truncated,
            stopwatch.Elapsed);
    }

    private static async Task<string> ReadCompletedOrEmptyAsync(Task<string> readTask)
    {
        try
        {
            return await readTask.ConfigureAwait(false);
        }
        catch
        {
            return string.Empty;
        }
    }

    private static void TryKill(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch
        {
            // Best-effort cleanup after a timeout.
        }
    }

    private static string LimitUtf8(string text, int maxBytes, ref bool truncated)
    {
        if (maxBytes <= 0)
        {
            return text;
        }

        var bytes = Encoding.UTF8.GetByteCount(text);
        if (bytes <= maxBytes)
        {
            return text;
        }

        truncated = true;
        var builder = new StringBuilder();
        var count = 0;
        foreach (var ch in text)
        {
            var next = Encoding.UTF8.GetByteCount([ch]);
            if (count + next > maxBytes)
            {
                break;
            }

            builder.Append(ch);
            count += next;
        }

        builder.AppendLine();
        builder.Append("[truncated]");
        return builder.ToString();
    }
}
