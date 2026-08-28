namespace AgapeApps.EzraReader.Publications.Parsers;

internal readonly struct ParserChunk
{
    public readonly int Order;
    public readonly WordToken[] Tokens;

    public ParserChunk(int order, WordToken[] tokens)
    {
        Order = order;
        Tokens = tokens;
    }
}