namespace AgapeApps.EzraReader.Publications.Helpers;

using System.Runtime.CompilerServices;

internal static class OrpCalculator
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Calculate(ReadOnlySpan<char> word)
    {
        int len = word.Length;

        return len switch
        {
            <= 1 => 0,
            <= 5 => 1,
            <= 9 => 2,
            <= 13 => 3,
            _ => 4
        };
    }
}