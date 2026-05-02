using WinScope.Core.Config;
using WinScope.Core.Models;

namespace WinScope.Core.Sysinternals;

public sealed class SysinternalsLocator
{
    public static readonly IReadOnlyList<string> MvpTools =
    [
        "handle.exe",
        "sigcheck.exe",
        "tcpvcon.exe"
    ];

    private static readonly string[] KnownFolders =
    [
        @"C:\Tools\Sysinternals",
        @"C:\Sysinternals",
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sysinternals")
    ];

    public IReadOnlyList<ToolLocation> LocateAll(WinScopeConfig config, IEnumerable<string>? tools = null)
        => (tools ?? MvpTools).Select(tool => Locate(tool, config)).ToArray();

    public ToolLocation Locate(string toolName, WinScopeConfig config)
    {
        if (!string.IsNullOrWhiteSpace(config.SysinternalsPath))
        {
            var configured = Path.Combine(EnvironmentPathExpander.Expand(config.SysinternalsPath), toolName);
            if (File.Exists(configured))
            {
                return new ToolLocation(toolName, configured, true, "config");
            }
        }

        var envPath = Environment.GetEnvironmentVariable("WINSCOPE_SYSINTERNALS_PATH");
        if (!string.IsNullOrWhiteSpace(envPath))
        {
            var candidate = Path.Combine(EnvironmentPathExpander.Expand(envPath), toolName);
            if (File.Exists(candidate))
            {
                return new ToolLocation(toolName, candidate, true, "WINSCOPE_SYSINTERNALS_PATH");
            }
        }

        var pathMatch = FindOnPath(toolName);
        if (pathMatch is not null)
        {
            return new ToolLocation(toolName, pathMatch, true, "PATH");
        }

        foreach (var folder in KnownFolders)
        {
            var candidate = Path.Combine(folder, toolName);
            if (File.Exists(candidate))
            {
                return new ToolLocation(toolName, candidate, true, "known-folder");
            }
        }

        return new ToolLocation(toolName, null, false, "not-found");
    }

    private static string? FindOnPath(string toolName)
    {
        var path = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        foreach (var segment in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            try
            {
                var candidate = Path.Combine(segment.Trim().Trim('"'), toolName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
            catch
            {
                // Ignore malformed PATH entries.
            }
        }

        return null;
    }
}
