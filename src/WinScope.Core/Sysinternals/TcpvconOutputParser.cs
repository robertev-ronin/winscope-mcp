using System.Text.RegularExpressions;
using WinScope.Core.Models;

namespace WinScope.Core.Sysinternals;

public sealed partial class TcpvconOutputParser
{
    public IReadOnlyList<NetworkConnectionEntry> Parse(string output, string? processFilter)
    {
        var rows = new List<NetworkConnectionEntry>();
        foreach (var line in output.SplitLines())
        {
            var trimmed = line.Trim();
            if (trimmed.Length == 0 || trimmed.StartsWith("TCPView", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var match = TcpLineRegex().Match(trimmed);
            if (!match.Success)
            {
                continue;
            }

            var processName = match.Groups["process"].Value.Trim();
            if (!string.IsNullOrWhiteSpace(processFilter) &&
                !processName.Contains(processFilter, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(match.Groups["pid"].Value, processFilter, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            rows.Add(new NetworkConnectionEntry(
                match.Groups["protocol"].Value,
                match.Groups["local"].Value,
                match.Groups["remote"].Value,
                match.Groups["state"].Value,
                int.TryParse(match.Groups["pid"].Value, out var pid) ? pid : null,
                processName,
                line));
        }

        return rows;
    }

    [GeneratedRegex(@"^(?<process>\S+)\s+(?<pid>\d+)\s+(?<protocol>TCP|UDP)\s+(?<local>\S+)\s+(?<remote>\S+)\s*(?<state>\S+)?", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    private static partial Regex TcpLineRegex();
}
