using WinScope.Core.Models;

namespace WinScope.Core.Sysinternals;

public sealed class SignatureOutputParser
{
    public SignatureCheckResult CreateResult(string path, string output, Execution.ExecutionResult execution)
    {
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in output.SplitLines())
        {
            var index = line.IndexOf(':');
            if (index <= 0)
            {
                continue;
            }

            var key = line[..index].Trim();
            var value = line[(index + 1)..].Trim();
            if (!fields.ContainsKey(key))
            {
                fields[key] = value;
            }
        }

        fields.TryGetValue("Verified", out var verified);
        fields.TryGetValue("Publisher", out var publisher);
        fields.TryGetValue("Company", out var company);
        fields.TryGetValue("Description", out var description);
        return new SignatureCheckResult(path, verified, publisher, company, description, output, execution);
    }
}
