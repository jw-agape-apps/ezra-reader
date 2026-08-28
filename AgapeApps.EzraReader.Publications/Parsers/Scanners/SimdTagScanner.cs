namespace AgapeApps.EzraReader.Publications.Parsers.Scanners;

using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.CompilerServices;

internal static unsafe class SimdTagScanner
{
    public static int FindTag(ReadOnlySpan<char> span, char tag)
    {
        if (Avx2.IsSupported)
            return FindTagAvx2(span, tag);

        return FindTagScalar(span, tag);
    }

    private static int FindTagScalar(ReadOnlySpan<char> span, char tag)
    {
        for (int i = 0; i < span.Length; i++)
            if (span[i] == tag)
                return i;

        return -1;
    }

    private static int FindTagAvx2(ReadOnlySpan<char> span, char tag)
    {
        int length = span.Length;
        int width = Vector256<ushort>.Count;

        var target = Vector256.Create((ushort)tag);

        fixed (char* ptr = span)
        {
            int i = 0;

            while (i <= length - width)
            {
                var vec = Avx.LoadVector256((ushort*)(ptr + i));

                var cmp = Avx2.CompareEqual(vec, target);

                int mask = Avx2.MoveMask(cmp.AsByte());

                if (mask != 0)
                {
                    int bit = BitOperations.TrailingZeroCount(mask);
                    return i + (bit / 2);
                }

                i += width;
            }

            for (; i < length; i++)
                if (span[i] == tag)
                    return i;
        }

        return -1;
    }
}