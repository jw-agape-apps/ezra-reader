namespace AgapeApps.EzraReader.Services;

using System.Collections.Generic;

public class ColorScheme
{
    public string FontColor { get; init; }
    public string BackgroundColor { get; init; }
    public string HighlightColor { get; init; }
}

public static class ColorSchemeSettings
{
    public static readonly Dictionary<string, ColorScheme> ColorSchemes = new()
    {
        ["white-on-black"] = new ColorScheme
        {
            FontColor = "#ffffff",
            BackgroundColor = "#272727",
            HighlightColor = "#f6861f",
        },
        ["black-on-white"] = new ColorScheme
        {
            FontColor = "#222222",
            BackgroundColor = "#fafafa",
            HighlightColor = "#f6861f",
        },
        ["beige"] = new ColorScheme
        {
            FontColor = "#836f5e",
            BackgroundColor = "#f8eed4",
            HighlightColor = "#f6861f",
        },
        ["black-on-white-max"] = new ColorScheme
        {
            FontColor = "#000000",
            BackgroundColor = "#ffffff",
            HighlightColor = "#205B6F",
        },
        ["black-on-white-9"] = new ColorScheme
        {
            FontColor = "#454545",
            BackgroundColor = "#fafafa",
            HighlightColor = "#204765",
        },
        ["black-on-white-45"] = new ColorScheme
        {
            FontColor = "#6B6B6B",
            BackgroundColor = "#fafafa",
            HighlightColor = "#537180",
        },
        ["white-on-black-45"] = new ColorScheme
        {
            FontColor = "#fafafa",
            BackgroundColor = "#6B6B6B",
            HighlightColor = "#E1D39C",
        },
        ["white-on-blue"] = new ColorScheme
        {
            FontColor = "#ffffff",
            BackgroundColor = "#0b3045",
            HighlightColor = "#E1D39C",
        },
        ["white-on-blue-45"] = new ColorScheme
        {
            FontColor = "#CCCCCC",
            BackgroundColor = "#205B6F",
            HighlightColor = "#DFC882",
        },
        ["blue-on-yellow-45"] = new ColorScheme
        {
            FontColor = "#107876",
            BackgroundColor = "#FFF3A8",
            HighlightColor = "#467750",
        },
        ["blue-on-blue-45"] = new ColorScheme
        {
            FontColor = "#155A7E",
            BackgroundColor = "#A9D3E5",
            HighlightColor = "#355F3D",
        },
        ["blue-on-white-45"] = new ColorScheme
        {
            FontColor = "#1D79AA",
            BackgroundColor = "#fafafa",
            HighlightColor = "#487F52",
        },
        ["black-on-yellow-45"] = new ColorScheme
        {
            FontColor = "#6B6B6B",
            BackgroundColor = "#FFF3A8",
            HighlightColor = "#447474",
        },
        ["black-on-blue-45"] = new ColorScheme
        {
            FontColor = "#616161",
            BackgroundColor = "#A9D3E5",
            HighlightColor = "#466372",
        },
        ["black-on-blue"] = new ColorScheme
        {
            FontColor = "#333333",
            BackgroundColor = "#A9D3E5",
            HighlightColor = "#00346B",
        },
    };
}
