namespace AgapeApps.EzraReader.Styles;

public class HorizontalSeparator : BoxView
{
    public HorizontalSeparator()
    {
        BackgroundColor = Themes.GetColor(ThemeKey.SeparatorColor);
        Color = Themes.GetColor(ThemeKey.SeparatorColor);
        VerticalOptions = LayoutOptions.Center;
        HeightRequest = 1;
    }
}

public class VerticalSeparator : BoxView
{
    public VerticalSeparator()
    {
        BackgroundColor = Themes.GetColor(ThemeKey.SeparatorColor);
        VerticalOptions = LayoutOptions.Center;
        HeightRequest = 12;
        WidthRequest = 1;
    }
}
