namespace AgapeApps.EzraReader.Styles;

public class TitleLabel : Label
{
    public TitleLabel()
    {
        FontSize = 16;
        TextColor = Themes.GetColor(ThemeKey.PrimaryTextColor);
        HorizontalOptions = LayoutOptions.Center;
        HorizontalTextAlignment = TextAlignment.Center;
        FontFamily = "Roboto-Medium";
        //LineHeight = {OnPlatform Android=1.5, Default=-1};
        LineHeight = -1;
    }
}

public class DescriptionLabel : Label
{
    public DescriptionLabel()
    {
        FontSize = 14;
        TextColor = Themes.GetColor(ThemeKey.PrimaryTextColor);
        HorizontalOptions = LayoutOptions.Center;
        HorizontalTextAlignment = TextAlignment.Center;
        FontFamily = "Roboto-Regular";
        //LineHeight = {OnPlatform Android=1.5, Default=-1};
        LineHeight = -1;
    }
}

public class SimpleLabel : Label
{
    public SimpleLabel()
    {
        TextColor = Themes.GetColor(ThemeKey.PrimaryTextColor);
        FontSize = 12;
        HorizontalOptions = LayoutOptions.Start;
        VerticalOptions = LayoutOptions.Center;
        HorizontalTextAlignment = TextAlignment.Start;
        VerticalTextAlignment = TextAlignment.Center;
        FontFamily = "Roboto-Regular";
        //LineHeight = {OnPlatform Android=1.5, Default=-1};
        LineHeight = -1;
    }
}
