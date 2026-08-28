namespace AgapeApps.EzraReader.Publications.Parsers.Scanners;

using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

internal static class UltraFastTagScanner
{
    public static int FindTag(ReadOnlySpan<char> span)
    {
        if (!Avx2.IsSupported)
            return span.IndexOf('<');

        var needle = Vector256.Create((short)'<');

        int width = Vector256<short>.Count;
        int i = 0;

        ref char searchSpace = ref MemoryMarshal.GetReference(span);

        while (i <= span.Length - width)
        {
            var block = Unsafe.ReadUnaligned<Vector256<short>>(
                ref Unsafe.As<char, byte>(ref Unsafe.Add(ref searchSpace, i)));

            var cmp = Avx2.CompareEqual(block, needle);

            int mask = Avx2.MoveMask(cmp.AsByte());

            if (mask != 0)
            {
                int offset = BitOperations.TrailingZeroCount(mask) / 2;
                return i + offset;
            }

            i += width;
        }

        int remainder = span.Slice(i).IndexOf('<');

        if (remainder < 0)
            return -1;

        return i + remainder;
    }
}