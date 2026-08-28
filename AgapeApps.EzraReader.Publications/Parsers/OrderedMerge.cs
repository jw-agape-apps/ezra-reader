namespace AgapeApps.EzraReader.Publications.Parsers;

internal static class OrderedMerge
{
    public static ChannelReader<WordToken> Merge(
        ChannelReader<ParserChunk> input)
    {
        var output = Channel.CreateUnbounded<WordToken>();

        _ = Task.Run(async () =>
        {
            var buffer = new SortedDictionary<int, ParserChunk>();

            int expected = 0;

            await foreach (var chunk in input.ReadAllAsync())
            {
                buffer[chunk.Order] = chunk;

                while (buffer.TryGetValue(expected, out var next))
                {
                    foreach (var token in next.Tokens)
                        await output.Writer.WriteAsync(token);

                    buffer.Remove(expected);
                    expected++;
                }
            }

            output.Writer.Complete();
        });

        return output.Reader;
    }
}