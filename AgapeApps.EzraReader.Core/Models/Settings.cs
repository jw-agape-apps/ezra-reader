namespace AgapeApps.EzraReader.Core.Models;

public static class Settings
{
    private static string? _localFolder;

    public static void SetLocalFolder(string folderName)
    {
        if (OperatingSystem.IsWindows())
        {
            _localFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AgapeApps",
                "EzraReader");
        }
        else
        {
            _localFolder = folderName;
        }

        if (!Directory.Exists(_localFolder))
            Directory.CreateDirectory(_localFolder);

        if (!Directory.Exists(Path.Combine(_localFolder, "epubs")))
            Directory.CreateDirectory(Path.Combine(_localFolder, "epubs"));

        if (!Directory.Exists(Path.Combine(_localFolder, "unzip")))
            Directory.CreateDirectory(Path.Combine(_localFolder, "unzip"));
    }

    public static string LocalFolder =>
        _localFolder ?? throw new InvalidOperationException(
            "Settings.Initialize must be called before using LocalFolder.");

    public static bool ThemeIsDark { get; set; } = false;
    public static bool HasInternetConnection { get; set; } = false;
    public static LanguageCode LanguageCode { get; set; } = LanguageCode.E;

    public static int WordsPerMinute { get; set; } = 250;
    public static string FontFamily { get; set; }
}
