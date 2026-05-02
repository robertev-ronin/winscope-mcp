using WinScope.Cli;
using WinScope.Core.Config;

namespace WinScope.Tests;

public sealed class ConfigAndCliTests
{
    [Fact]
    public async Task ConfigManager_Creates_Config_File()
    {
        var temp = Path.Combine(Path.GetTempPath(), "winscope-tests", Guid.NewGuid().ToString("N"), "config.json");
        var manager = new ConfigManager(temp);

        await manager.EnsureExistsAsync();

        Assert.True(File.Exists(temp));
    }

    [Fact]
    public async Task Cli_Prints_Help()
    {
        using var writer = new StringWriter();
        var exitCode = await new WinScopeCli(writer, writer).RunAsync(["--help"]);

        Assert.Equal(0, exitCode);
        Assert.Contains("WinScope MCP", writer.ToString());
    }
}
