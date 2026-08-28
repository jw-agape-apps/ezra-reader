namespace AgapeApps.EzraReader.Publications.Helpers;

public sealed class ReaderEngine
{
    private TokenIndex[] _tokens = [];
    private int _index;

    public void LoadChapter(ChapterIndex chapter)
    {
        _tokens = chapter.Tokens;
        _index = 0;
    }

    public TokenIndex Next()
    {
        if (_index >= _tokens.Length)
            return default;

        return _tokens[_index++];
    }

    public bool HasNext => _index < _tokens.Length;

    public void Reset() => _index = 0;
}