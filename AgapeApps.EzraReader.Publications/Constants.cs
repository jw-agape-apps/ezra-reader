namespace AgapeApps.EzraReader.Publications;

internal sealed class Constants
{
    public const string JW_CDN = "https://b.jw-cdn.org/apis/pub-media/GETPUBMEDIALINKS?";
    public const string WOL_E = "https://wol.jw.org/wol/dt/r1/lp-e";
    public const string WOL_IMG = "https://assetsnffrgf-a.akamaihd.net/assets/m/";

    public const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;
}
