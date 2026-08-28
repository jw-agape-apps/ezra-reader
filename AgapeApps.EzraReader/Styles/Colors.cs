namespace AgapeApps.EzraReader.Styles;

public static class ColorStyle
{
    private static readonly Dictionary<ColorKey, string> Colors = new()
    {
        { ColorKey.EntryPlaceholderColor, "#A0FFFFFF" },
        { ColorKey.GradientStartColor, "#012E8B" },
        { ColorKey.GradientEndColor, "#3F0041" },
        { ColorKey.GradientStart, "#713d74" },
        { ColorKey.GradientEnd, "#221e60" },
        { ColorKey.TwitterBlue, "#55acee" },
        { ColorKey.Red, "#dc4e41" },
        { ColorKey.FacebookBlue, "#4267B2" },
        { ColorKey.LightGreen, "#35c659" },
        { ColorKey.FacebookLogin, "#3b5998" },
        { ColorKey.Transparent, "Transparent" },
        { ColorKey.Link, "#567cd7" },
        { ColorKey.Steel, "#788396" },
        { ColorKey.Gold, "#fcbc0f" },
        { ColorKey.DullRed, "#c04848" },
        { ColorKey.DeepPurple, "#480048" },
        { ColorKey.Green, "#7ed321" },
        { ColorKey.Liliac, "#d483fc" },
        { ColorKey.PurpleishBlue, "#5d4cf7" },
        { ColorKey.BrightCyan, "#3cdeff" },
        { ColorKey.LemonLime, "#bdff27" },
        { ColorKey.VioletGradientStart, "#373668" },
        { ColorKey.VioletGradientEnd, "#24243b" },
        { ColorKey.PinkGradientStart, "#d54381" },
        { ColorKey.PinkGradientEnd, "#7644ad" },
        { ColorKey.PrimaryFormsColor, "#7633DA" },
        { ColorKey.PrimaryTextColor, "#313032" },
        { ColorKey.SecondaryTextColor, "#5F5E60" },
    };
}

public enum ColorKey
{
    EntryPlaceholderColor,
    GradientStartColor,
    GradientEndColor,
    GradientStart,
    GradientEnd,
    TwitterBlue,
    Red,
    FacebookBlue,
    LightGreen,
    FacebookLogin,
    Transparent,
    Link,
    Steel,
    Gold,
    DullRed,
    DeepPurple,
    Green,
    Liliac,
    PurpleishBlue,
    BrightCyan,
    LemonLime,
    VioletGradientStart,
    VioletGradientEnd,
    PinkGradientStart,
    PinkGradientEnd,
    PrimaryFormsColor,
    PrimaryTextColor,
    SecondaryTextColor,
}

