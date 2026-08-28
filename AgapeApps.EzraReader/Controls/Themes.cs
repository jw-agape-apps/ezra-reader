namespace AgapeApps.EzraReader.Controls;

internal static class Themes
{
    private static readonly Lazy<Dictionary<ThemeType, Dictionary<ThemeKey, string>>> ThemeColors = new(() => new()
    {
        [ThemeType.Dark] = new()
        {
            { ThemeKey.PrimaryDarkColor, "#2A89FF" },
            { ThemeKey.PrimaryDarkenColor, "#0B78FF" },
            { ThemeKey.PrimaryLighterColor, "#71B0FF" },
            { ThemeKey.PrimaryGradient, "#3E65FF" },
            { ThemeKey.PrimaryLight, "#A4CDFF" },
            { ThemeKey.SecondaryGradient, "#9683FC" },
            { ThemeKey.Secondary, "#9683FC" },
            { ThemeKey.Green, "#7ED321" },
            { ThemeKey.Red, "#FF4A4A" },
            { ThemeKey.Orange, "#FF844A" },
            { ThemeKey.Blue, "#4ACAFF" },
            { ThemeKey.HyperLink, "#3EAFFF" },
            { ThemeKey.Gray100, "#333942" },
            { ThemeKey.Gray200, "#454D59" },
            { ThemeKey.Gray300, "#57616F" },
            { ThemeKey.Gray400, "#656F81" },
            { ThemeKey.Gray500, "#737E91" },
            { ThemeKey.Gray600, "#848E9F" },
            { ThemeKey.Gray700, "#9BA3B1" },
            { ThemeKey.Gray800, "#BDC3CB" },
            { ThemeKey.Gray900, "#EBEDEF" },
            { ThemeKey.GrayBg, "#2F343C" },
            { ThemeKey.GrayBlack, "#000000" },
            { ThemeKey.GrayWhite, "#ffffff" },
            { ThemeKey.GrayShadowColor, "#333942" },
            { ThemeKey.GrayShadowBackgroundColor, "#2F343C" },
            { ThemeKey.PrimaryColor, "#8D4CF5" },
            { ThemeKey.SecondaryTextColor, "#929092" },
            { ThemeKey.PlaceholderTextColor, "#878386" },
            { ThemeKey.SeparatorColor, "#474648" },
            { ThemeKey.PrimaryTextColor, "#FFFFFF" },
            { ThemeKey.BackgroundColor, "#1C1B1D" },
            { ThemeKey.SentMessageColor, "#313032" },
            { ThemeKey.ReceivedMessageColor, "#35303C" },
            { ThemeKey.SelectionBackground, "#2e2e2e" },


        },
        [ThemeType.Light] = new()
        {
            { ThemeKey.PrimaryDarkColor, "#d0424f" },
            { ThemeKey.PrimaryDarkenColor, "#ab3641" },
            { ThemeKey.PrimaryLighterColor, "#edcacd" },
            { ThemeKey.PrimaryGradient, "#e83f94" },
            { ThemeKey.PrimaryLight, "#ffe8f4" },
            { ThemeKey.SecondaryGradient, "#7644ad" },
            { ThemeKey.Secondary, "#d54381" },
            { ThemeKey.Green, "#7ed321" },
            { ThemeKey.Red, "#ff4a4a" },
            { ThemeKey.Orange, "#ff844a" },
            { ThemeKey.Blue, "#4acaff" },
            { ThemeKey.HyperLink, "#567cd7" },
            { ThemeKey.Gray100, "#f6f7f8" },
            { ThemeKey.Gray200, "#ebecef" },
            { ThemeKey.Gray300, "#ced2d9" },
            { ThemeKey.Gray400, "#b2b8c2" },
            { ThemeKey.Gray500, "#959eac" },
            { ThemeKey.Gray600, "#788396" },
            { ThemeKey.Gray700, "#606a7b" },
            { ThemeKey.Gray800, "#4a515e" },
            { ThemeKey.Gray900, "#333942" },
            { ThemeKey.GrayBlack, "#000000" },
            { ThemeKey.GrayWhite, "#ffffff" },
            { ThemeKey.GrayBg, "#ffffff" },
            { ThemeKey.GrayShadowColor, "#ffffff" },
            { ThemeKey.GrayShadowBackgroundColor, "#f6f7f8" },
            { ThemeKey.PrimaryColor, "#7633DA" },
            { ThemeKey.SecondaryTextColor, "#5F5E60" },
            { ThemeKey.PlaceholderTextColor, "#ADAAAC" },
            { ThemeKey.SeparatorColor, "#E5E1E3" },
            { ThemeKey.PrimaryTextColor, "#313032" },
            { ThemeKey.BackgroundColor, "#FFFFFF" },
            { ThemeKey.SentMessageColor, "#FCF8FA" },
            { ThemeKey.ReceivedMessageColor, "#F7EDFF" },
            { ThemeKey.SelectionBackground, "#e8e4ec" },
        }
    });

    public static Color GetColor(ThemeKey key)
    {
        var currentTheme = Settings.ThemeIsDark ? ThemeType.Dark : ThemeType.Light;
        return ThemeColors.Value[currentTheme].TryGetValue(key, out var hex)
            ? Color.FromArgb(hex)
            : Colors.Transparent; // Fallback
    }
}

internal enum ThemeType
{
    Dark,
    Light
}

internal enum ThemeKey
{
    PrimaryDarkColor,
    PrimaryDarkenColor,
    PrimaryLighterColor,
    PrimaryGradient,
    PrimaryLight,
    SecondaryGradient,
    Secondary,
    Green,
    Red,
    Orange,
    Blue,
    HyperLink,
    Gray100,
    Gray200,
    Gray300,
    Gray400,
    Gray500,
    Gray600,
    Gray700,
    Gray800,
    Gray900,
    GrayBg,
    GrayBlack,
    GrayWhite,
    GrayShadowColor,
    GrayShadowBackgroundColor,
    PrimaryColor,
    SecondaryTextColor,
    PlaceholderTextColor,
    SeparatorColor,
    PrimaryTextColor,
    BackgroundColor,
    SentMessageColor,
    ReceivedMessageColor,
    SelectionBackground,
}
