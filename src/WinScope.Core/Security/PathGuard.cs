namespace WinScope.Core.Security;

public static class PathGuard
{
    public static string RequireExistingPath(string path)
    {
        var fullPath = Path.GetFullPath(Environment.ExpandEnvironmentVariables(path.Trim().Trim('"')));
        if (!File.Exists(fullPath) && !Directory.Exists(fullPath))
        {
            throw new FileNotFoundException($"Path does not exist: {fullPath}", fullPath);
        }

        return fullPath;
    }
}
