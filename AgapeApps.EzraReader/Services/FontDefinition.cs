namespace AgapeApps.EzraReader.Services;

public class FontDefinition
{
    public string FontName { get; set; }
    public string FontBackup { get; set; }
}

public class FontSettings
{
    public Dictionary<string, FontDefinition> Fonts { get; } = new()
    {
        { "georgia", new () { FontName = "Georgia", FontBackup = "serif" } },
        { "open-sans", new () { FontName = "Open Sans", FontBackup = "sans-serif" } },
        { "bookerly", new () { FontName = "Bookerly", FontBackup = "serif" } },
        { "garamond", new () { FontName = "Garamond", FontBackup = "serif" } },
        { "helvetica-neue", new () { FontName = "Helvetica Neue", FontBackup = "sans-serif" } },
        { "merriweather", new () { FontName = "Merriweather", FontBackup = "serif" } },
        { "minion", new () { FontName = "Minion", FontBackup = "serif" } },
        { "tisa", new () { FontName = "Tisa", FontBackup = "serif" } },
        { "dyslexie", new () { FontName = "Dyslexie", FontBackup = "sans-serif" } },
        { "arial", new () { FontName = "Arial", FontBackup = "sans-serif" } }
    };
}
