namespace AgapeApps.EzraReader.Publications.Parsers;

internal sealed class StreamingReaderBuffer
{
    private readonly ChannelReader<WordToken> _reader;

    public WordToken Current { get; private set; }

    public StreamingReaderBuffer(ChannelReader<WordToken> reader)
    {
        _reader = reader;
    }

    public async ValueTask<WordToken> Next()
    {
        if (await _reader.WaitToReadAsync())
        {
            if (_reader.TryRead(out var token))
            {
                Current = token;
                return token;
            }
        }

        return default;
    }
}