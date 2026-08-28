namespace AgapeApps.EzraReader.Publications.Helpers;

using System.IO.MemoryMappedFiles;
using System.Text;

internal static class MemoryMappedHtmlReader
{
    public static string Read(string path)
    {
        using var mmf = MemoryMappedFile.CreateFromFile(
            path,
            FileMode.Open,
            null,
            0,
            MemoryMappedFileAccess.Read);

        using var accessor = mmf.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read);

        var length = accessor.Capacity;

        byte[] buffer = new byte[length];

        accessor.ReadArray(0, buffer, 0, buffer.Length);

        return Encoding.UTF8.GetString(buffer);
    }
}