using System.Text.RegularExpressions;
using WinScope.Core.Models;

namespace WinScope.Core.Sysinternals;

public sealed partial class HandleOutputParser
{
    public IReadOnlyList<FileLockOwner> Parse(string output)
    {
        var owners = new List<FileLockOwner>();
        foreach (var line in output.SplitLines())
        {
            var match = HandleLineRegex().Match(line);
            if (!match.Success)
            {
                continue;
            }

            owners.Add(new FileLockOwner(
                match.Groups["name"].Value.Trim(),
                int.TryParse(match.Groups["pid"].Value, out var pid) ? pid : null,
                match.Groups["handle"].Success ? match.Groups["handle"].Value.Trim() : null,
                match.Groups["type"].Success ? match.Groups["type"].Value.Trim() : null,
                line));
        }

        return owners;
    }

    [GeneratedRegex(@"^(?<name>.+?)\s+pid:\s*(?<pid>\d+)(?:\s+type:\s*(?<type>\S+))?(?:\s+(?<handle>[0-9A-Fa-f]+):)?", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    private static partial Regex HandleLineRegex();
}
