using System.Text.RegularExpressions;

namespace WinScope.Core.Security;

public sealed partial class Redactor
{
    public string Redact(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        var result = GitHubPatRegex().Replace(value, "[redacted-github-pat]");
        result = AwsAccessKeyRegex().Replace(result, "[redacted-aws-key]");
        result = BearerRegex().Replace(result, "Bearer [redacted-token]");
        result = SqlConnectionRegex().Replace(result, "Password=[redacted]");
        result = JwtRegex().Replace(result, "[redacted-jwt]");
        result = PrivateKeyRegex().Replace(result, "[redacted-private-key]");
        result = LongBase64Regex().Replace(result, "[redacted-base64]");
        return result;
    }

    [GeneratedRegex(@"github_pat_[A-Za-z0-9_]{40,}|gh[pousr]_[A-Za-z0-9_]{30,}", RegexOptions.Compiled)]
    private static partial Regex GitHubPatRegex();

    [GeneratedRegex(@"AKIA[0-9A-Z]{16}", RegexOptions.Compiled)]
    private static partial Regex AwsAccessKeyRegex();

    [GeneratedRegex(@"Bearer\s+[A-Za-z0-9._~+/=-]{20,}", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    private static partial Regex BearerRegex();

    [GeneratedRegex(@"Password\s*=\s*[^;]+", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    private static partial Regex SqlConnectionRegex();

    [GeneratedRegex(@"eyJ[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}", RegexOptions.Compiled)]
    private static partial Regex JwtRegex();

    [GeneratedRegex(@"-----BEGIN [A-Z ]*PRIVATE KEY-----[\s\S]*?-----END [A-Z ]*PRIVATE KEY-----", RegexOptions.Compiled)]
    private static partial Regex PrivateKeyRegex();

    [GeneratedRegex(@"(?<![A-Za-z0-9+/])[A-Za-z0-9+/]{120,}={0,2}(?![A-Za-z0-9+/])", RegexOptions.Compiled)]
    private static partial Regex LongBase64Regex();
}
