namespace WinScope.Core.Execution;

public sealed class CommandPolicy
{
    private static readonly HashSet<string> AllowedTools = new(StringComparer.OrdinalIgnoreCase)
    {
        "handle.exe",
        "sigcheck.exe",
        "listdlls.exe",
        "tcpvcon.exe",
        "autorunsc.exe",
        "accesschk.exe",
        "procdump.exe"
    };

    private static readonly HashSet<string> ExcludedTools = new(StringComparer.OrdinalIgnoreCase)
    {
        "psexec.exe",
        "pskill.exe",
        "movefile.exe",
        "sdelete.exe",
        "notmyfault.exe",
        "regjump.exe",
        "ru.exe"
    };

    public void EnsureAllowedTool(string fileName)
    {
        var name = Path.GetFileName(fileName);
        if (ExcludedTools.Contains(name))
        {
            throw new InvalidOperationException($"Tool '{name}' is intentionally excluded from WinScope.");
        }

        if (!AllowedTools.Contains(name))
        {
            throw new InvalidOperationException($"Tool '{name}' is not a typed WinScope diagnostic wrapper.");
        }
    }
}
