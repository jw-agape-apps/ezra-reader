namespace AgapeApps.EzraReader.Publications.Helpers;

public static class EpubValidationRules
{
    private static readonly Regex MwbRegex = new(@"^mwb_[A-Z]{1,3}_202\d(0[1-9]|1[0-2])\.epub$", RegexOptions.IgnoreCase);
    private static readonly Regex WRegex = new(@"^w_[A-Z]{1,3}_202\d(0[1-9]|1[0-2])\.epub$", RegexOptions.IgnoreCase);

    public static bool IsMWBEpub(string name)
    {
        return MwbRegex.IsMatch(name);
    }

    public static bool IsWEpub(string name)
    {
        return WRegex.IsMatch(name);
    }

    public static bool IsValidEpub(object input)
    {
        var filename = GetEpubFileName(input);
        return IsMWBEpub(filename) || IsWEpub(filename);
    }

    public static bool IsValidEpubIssue(object input)
    {
        var filename = GetEpubFileName(input);
        var isMWB = IsMWBEpub(filename);
        var isW = IsWEpub(filename);

        var parts = filename.Split('_');
        if (parts.Length < 3) return false;

        if (!int.TryParse(parts[2].Replace(".epub", ""), out int issue))
            return false;

        if (isMWB && issue < 202207) return false;
        if (isW && issue < 202304) return false;

        return true;
    }

    public static int GetEpubYear(object input)
    {
        var filename = GetEpubFileName(input);
        var parts = filename.Split('_');
        return int.Parse(parts[2].Substring(0, 4));
    }

    public static string GetEpubLanguage(object input)
    {
        var filename = GetEpubFileName(input);
        return filename.Split('_')[1];
    }

    private static string GetEpubFileName(object input)
    {
        return input switch
        {
            string s => Path.GetFileName(s),
            FileInfo fi => fi.Name,
            _ => throw new ArgumentException("Ongeldig type voor EPUB-bestandsnaam")
        };
    }
}
