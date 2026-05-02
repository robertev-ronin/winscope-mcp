using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WinScope.Core;

namespace WinScope.Mcp;

public static class McpServerHost
{
    public static async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        var builder = Host.CreateApplicationBuilder([]);
        builder.Logging.ClearProviders();
        builder.Services.AddSingleton<DiagnosticService>();
        builder.Services
            .AddMcpServer()
            .WithStdioServerTransport()
            .WithTools<WinScopeMcpTools>();

        await builder.Build().RunAsync(cancellationToken).ConfigureAwait(false);
        return 0;
    }
}
