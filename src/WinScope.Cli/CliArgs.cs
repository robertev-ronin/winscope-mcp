namespace WinScope.Cli;

public sealed class CliArgs
{
    private readonly string[] _args;

    public CliArgs(string[] args)
    {
        _args = args;
    }

    public bool Has(string name)
        => _args.Any(arg => string.Equals(arg, name, StringComparison.OrdinalIgnoreCase));

    public string? Value(string name)
    {
        for (var i = 0; i < _args.Length; i++)
        {
            if (!string.Equals(_args[i], name, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            return i + 1 < _args.Length ? _args[i + 1] : null;
        }

        return null;
    }

    public int IntValue(string name, int defaultValue)
        => int.TryParse(Value(name), out var parsed) ? parsed : defaultValue;

    public IReadOnlyList<string> Positionals()
    {
        var values = new List<string>();
        for (var i = 0; i < _args.Length; i++)
        {
            var arg = _args[i];
            if (arg.StartsWith('-'))
            {
                if (i + 1 < _args.Length && !_args[i + 1].StartsWith('-'))
                {
                    i++;
                }

                continue;
            }

            values.Add(arg);
        }

        return values;
    }
}
