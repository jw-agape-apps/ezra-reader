namespace AgapeApps.EzraReader.Publications.Parsers;

using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Runtime.InteropServices;

internal static class SimdWhitespace
{
    public static int Remove(ReadOnlySpan<char> source, Span<char> destination)
    {
        int i = 0;
        int j = 0;

        if (Avx2.IsSupported)
        {
            int width = Vector256<ushort>.Count;

            var space = Vector256.Create((ushort)' ');

            ref char srcRef = ref MemoryMarshal.GetReference(source);

            while (i <= source.Length - width)
            {
                // load vector
                var vecChar = Vector256.LoadUnsafe(ref srcRef, (nuint)i);

                // cast char -> ushort
                var vec = vecChar.AsUInt16();

                // compare
                var mask = Avx2.CompareEqual(vec, space);

                // MoveMask expects bytes
                int bitMask = Avx2.MoveMask(mask.AsByte());

                if (bitMask == 0)
                {
                    source.Slice(i, width).CopyTo(destination.Slice(j));
                    j += width;
                }

                i += width;
            }
        }

        for (; i < source.Length; i++)
        {
            char c = source[i];

            if (!char.IsWhiteSpace(c))
                destination[j++] = c;
        }

        return j;
    }
}