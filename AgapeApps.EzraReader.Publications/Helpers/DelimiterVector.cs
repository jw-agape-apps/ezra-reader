namespace AgapeApps.EzraReader.Publications.Helpers;

using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

internal static class DelimiterVector
{
    public static bool ContainsDelimiter(Vector256<ushort> vec)
    {
        var space = Vector256.Create((ushort)' ');
        var dot = Vector256.Create((ushort)'.');
        var comma = Vector256.Create((ushort)',');
        var ex = Vector256.Create((ushort)'!');

        var mask =
            Avx2.CompareEqual(vec, space) |
            Avx2.CompareEqual(vec, dot) |
            Avx2.CompareEqual(vec, comma) |
            Avx2.CompareEqual(vec, ex);

        return Avx2.MoveMask(mask.AsByte()) != 0;
    }
}