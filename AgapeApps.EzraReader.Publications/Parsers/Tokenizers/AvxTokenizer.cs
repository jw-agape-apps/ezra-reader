namespace AgapeApps.EzraReader.Publications.Parsers.Tokenizers;

using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

internal static class AvxTokenizer
{
    public static unsafe int FindDelimiter(ReadOnlySpan<char> span)
    {
        if (Avx512BW.IsSupported)
        {
            int width = 32; // chars (64 bytes)

            fixed (char* ptr = span)
            {
                int i = 0;

                while (i <= span.Length - width)
                {
                    var vec = Avx512BW.LoadVector512((ushort*)(ptr + i));

                    var space = Vector512.Create((ushort)' ');
                    var mask = Avx512BW.CompareEqual(vec, space);

                    if (!mask.Equals(Vector512<ushort>.Zero))
                        return i + BitOperations.TrailingZeroCount(mask.ExtractMostSignificantBits());

                    i += width;
                }

                return -1;
            }
        }

        return span.IndexOf(' ');
    }
}