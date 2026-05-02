using System.Text.Json;

namespace WinScope.Core.Config;

public sealed class ConfigManager
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public ConfigManager(string? configPath = null)
    {
        ConfigPath = string.IsNullOrWhiteSpace(configPath)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WinScope",
                "winscope.config.json")
            : EnvironmentPathExpander.Expand(configPath);
    }

    public string ConfigPath { get; }

    public async Task<WinScopeConfig> LoadOrDefaultAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(ConfigPath))
        {
            return new WinScopeConfig();
        }

        await using var stream = File.OpenRead(ConfigPath);
        return await JsonSerializer.DeserializeAsync<WinScopeConfig>(stream, JsonOptions, cancellationToken)
                   .ConfigureAwait(false) ??
               new WinScopeConfig();
    }

    public async Task<WinScopeConfig> EnsureExistsAsync(CancellationToken cancellationToken = default)
    {
        var config = await LoadOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        await SaveAsync(config, cancellationToken).ConfigureAwait(false);
        return config;
    }

    public async Task SaveAsync(WinScopeConfig config, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(ConfigPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var stream = File.Create(ConfigPath);
        await JsonSerializer.SerializeAsync(stream, config, JsonOptions, cancellationToken).ConfigureAwait(false);
        await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }
}
