namespace AgapeApps.EzraReader.Publications.Parsers;

internal sealed class WordPool
{
    private readonly Dictionary<string, string> _pool = new(8192);

    public string Intern(ReadOnlySpan<char> span)
    {
        var str = span.ToString();

        if (_pool.TryGetValue(str, out var existing))
            return existing;

        _pool[str] = str;
        return str;
    }
}