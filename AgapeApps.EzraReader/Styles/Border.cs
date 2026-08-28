namespace AgapeApps.EzraReader.Styles;

public static class BorderStyle 
{
    public static Color BorderBackgroundColor = Color.FromArgb("#20FFFFFF");
}

public class LoginFormBorderlessEntryBorder : Border
{
    public LoginFormBorderlessEntryBorder()
    {
        BackgroundColor = BorderStyle.BorderBackgroundColor;
        Stroke = Microsoft.Maui.Graphics.Colors.Transparent;
        StrokeShape = new RoundRectangle { CornerRadius = 20 };
        StrokeThickness = 1;
    }
}

public class ThemeBorder : Border
{
    public ThemeBorder()
    {
        BackgroundColor = Themes.GetColor(ThemeKey.GrayBg);
        Stroke = Microsoft.Maui.Graphics.Colors.Transparent;
        StrokeShape = new RoundRectangle { CornerRadius = 10 };
        HorizontalOptions = LayoutOptions.Fill;
    }
}

public class DataFormBorderlessEntryBorder : Border
{
    public DataFormBorderlessEntryBorder()
    {
        BackgroundColor = Themes.GetColor(ThemeKey.GrayBg);
        Stroke = Themes.GetColor(ThemeKey.Gray300);
        StrokeShape = new RoundRectangle { CornerRadius = 4 };
        VerticalOptions = LayoutOptions.Center;
    }
}

public class ProfileBorder : Border
{
    public ProfileBorder()
    {
        StrokeThickness = 1;
        Stroke = Themes.GetColor(ThemeKey.GrayBg);
        StrokeShape = new RoundRectangle { CornerRadius = 20 };
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
    }
}
