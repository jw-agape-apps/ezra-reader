namespace AgapeApps.EzraReader.Styles;

public class GradientButton : SfButton
{
    public GradientButton()
    {
        Background = new LinearGradientBrush
        {
            GradientStops =
            {
                new () { Color = Color.FromArgb("#0D62D4"), Offset = 0 },
                new () { Color = Color.FromArgb("#9F3CDC"), Offset = 1 },
            }
        };
        TextColor = Themes.GetColor(ThemeKey.GrayWhite);
        FontFamily = "Roboto-Medium";
        FontSize = 16;
        HeightRequest = 40;
        CornerRadius = 20;
        HorizontalTextAlignment = TextAlignment.Center;
        VerticalTextAlignment = TextAlignment.Center;
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
    }
}

public class TransparentButton : SfButton
{
    public TransparentButton()
    {
        Background = Microsoft.Maui.Graphics.Colors.Transparent;
        TextColor = Themes.GetColor(ThemeKey.PrimaryColor);
        FontFamily = "Roboto-Medium";
        FontSize = 14;
        CornerRadius = 4;
        HorizontalTextAlignment = TextAlignment.Start;
        VerticalTextAlignment = TextAlignment.Start;
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
    }
}

public class SimpleButton : SfButton
{
    public SimpleButton()
    {
        Background = Themes.GetColor(ThemeKey.GrayWhite);
        TextColor = Themes.GetColor(ThemeKey.PrimaryColor);
        FontFamily = "Roboto-Medium";
        FontSize = 14;
        WidthRequest = 155;
        CornerRadius = 1;
        HorizontalTextAlignment = TextAlignment.Center;
        VerticalTextAlignment = TextAlignment.Center;
    }
}

public class FormsButton : SfButton
{
    public FormsButton()
    {
        Background = Themes.GetColor(ThemeKey.PrimaryColor);
        TextColor = Themes.GetColor(ThemeKey.GrayWhite);
        FontFamily = "Roboto-Medium";
        FontSize = 16;
        HeightRequest = 40;
        CornerRadius = 20;
        HorizontalTextAlignment = TextAlignment.Center;
        VerticalTextAlignment = TextAlignment.Center;
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
    }
}
