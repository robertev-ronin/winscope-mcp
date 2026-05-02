namespace WinScope.Core.Sysinternals;

internal static class StringExtensions
{
    public static IEnumerable<string> SplitLines(this string value)
        => value.Split(["\r\n", "\n"], StringSplitOptions.None)
            .Select(static line => line.TrimEnd('\r'))
            .Where(static line => !string.IsNullOrWhiteSpace(line));
}
