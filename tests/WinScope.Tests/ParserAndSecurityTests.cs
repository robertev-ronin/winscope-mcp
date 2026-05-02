using WinScope.Core.Security;
using WinScope.Core.Sysinternals;

namespace WinScope.Tests;

public sealed class ParserAndSecurityTests
{
    [Fact]
    public void Redactor_Removes_Common_Secrets()
    {
        var fakeGithubToken = string.Concat("github", "_pat", "_abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789");
        var fakeBearerToken = string.Concat("Bearer ", "abcdefghijklmnopqrstuvwxyz012345");
        var input = $"{fakeGithubToken} {fakeBearerToken} Password=hello;";
        var redacted = new Redactor().Redact(input);

        Assert.DoesNotContain(fakeGithubToken, redacted);
        Assert.DoesNotContain("abcdefghijklmnopqrstuvwxyz012345", redacted);
        Assert.Contains("[redacted-github-pat]", redacted);
        Assert.Contains("Bearer [redacted-token]", redacted);
        Assert.Contains("Password=[redacted]", redacted);
    }

    [Fact]
    public void HandleParser_Extracts_Process_And_Pid()
    {
        const string sample = "dotnet.exe           pid: 1234   type: File           3A4: C:\\src\\app\\bin\\Debug\\App.dll";

        var owners = new HandleOutputParser().Parse(sample);

        Assert.Single(owners);
        Assert.Equal("dotnet.exe", owners[0].ProcessName);
        Assert.Equal(1234, owners[0].ProcessId);
        Assert.Equal("File", owners[0].Type);
    }

    [Fact]
    public void TcpParser_Filters_By_Process()
    {
        const string sample = "dotnet.exe 1234 TCP 127.0.0.1:5000 0.0.0.0:0 LISTENING";

        var rows = new TcpvconOutputParser().Parse(sample, "dotnet");

        Assert.Single(rows);
        Assert.Equal("TCP", rows[0].Protocol);
        Assert.Equal(1234, rows[0].ProcessId);
    }
}
