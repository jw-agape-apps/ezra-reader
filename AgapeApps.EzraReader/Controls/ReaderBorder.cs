namespace AgapeApps.EzraReader.Controls;

public static class ReaderBorder
{
    public static Border Create(
        View content,
        int cornerRadius = 10,
        double width = -1, double height = -1)
    {
        return new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = cornerRadius },
            Shadow = new Shadow
            {
                Brush = new SolidColorBrush(Colors.Black),
                Offset = new Point(0, 4),
                Opacity = 0.3f,
                Radius = cornerRadius
            },
            Padding = 10,
            WidthRequest = width,
            HeightRequest = height,
            BackgroundColor = Themes.GetColor(ThemeKey.BackgroundColor),
            Margin = new Thickness(10, 0, 10, 10),
            Content = content
        };
    }
}
