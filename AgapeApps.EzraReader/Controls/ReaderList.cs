namespace AgapeApps.EzraReader.Controls;

public class ReaderListGrid : Grid
{
    private Border _searchBarRow;

    public ReaderListGrid()
    {
        _searchBarRow = new Border
        {
            IsVisible = false,
            HeightRequest = 48,
            StrokeShape = new RoundRectangle { CornerRadius = 5 },
            Shadow = new Shadow
            {
                Brush = new SolidColorBrush(Colors.Black),
                Offset = new Point(0, 4),
                Opacity = 0.3f,
                Radius = 5
            },
            Margin = DeviceInfo.Platform == DevicePlatform.WinUI
                    ? new Thickness(-5)
                    : DeviceInfo.Platform == DevicePlatform.MacCatalyst
                        ? new Thickness(-5)
                        : new Thickness(0),
            Padding = DeviceInfo.Platform == DevicePlatform.Android
                    ? new Thickness(8)
                    : DeviceInfo.Platform == DevicePlatform.iOS
                        ? new Thickness(8)
                        : DeviceInfo.Platform == DevicePlatform.WinUI
                            ? new Thickness(0, 7, 12, 6)
                            : DeviceInfo.Platform == DevicePlatform.MacCatalyst
                                ? new Thickness(0, 7, 12, 6)
                                : new Thickness(0),
            HorizontalOptions = LayoutOptions.FillAndExpand,
            BackgroundColor = Themes.GetColor(ThemeKey.BackgroundColor),
            Stroke = Color.FromArgb("#2121210A"),
        };

        Margin = new Thickness(0);
        RowDefinitions = Rows.Define(0, 30, Star);
        Children.Add(_searchBarRow);
    }
}

public class ReaderListView : ListView
{
    public ReaderListView()
    {
        HeightRequest = 56;
        //ScrollBarVisibility = ScrollBarVisibility.Never;
        SelectionMode = ListViewSelectionMode.Single;
        VerticalOptions = LayoutOptions.Fill;
    }
}

public class ListBorder : Border
{
    public ListBorder()
    {
        //Stroke = new SolidColorBrush(new Color(0.7019608f, 38f / 51f, 0.768627465f, 1f));
        VerticalOptions = LayoutOptions.Fill;
        HorizontalOptions = LayoutOptions.Fill;
        StrokeShape = new RoundRectangle { CornerRadius = 10 };
        Shadow = new Shadow
        {
            Brush = new SolidColorBrush(Colors.Black),
            Offset = new Point(0, 4),
            Opacity = 0.3f,
            Radius = 10
        };
        Background = Colors.White;
        BackgroundColor = Themes.GetColor(ThemeKey.BackgroundColor);
    }
}
public class ListHeaderLabel : Label
{
    public ListHeaderLabel(string text = null)
    {
        Text = text;
        HorizontalOptions = LayoutOptions.Start;
        TextColor = Color.FromArgb("#666666");
        CharacterSpacing = 0.15;
        FontFamily = "Roboto-Regular";
        FontSize = 14;
        FontAttributes = FontAttributes.Bold;
    }
}
public class ListDetailLabel : Label
{
    public ListDetailLabel()
    {
        VerticalOptions = LayoutOptions.Center;
        TextColor = Color.FromArgb("#DE000000");
        CharacterSpacing = 0.5;
        FontFamily = "Roboto-Regular";
        FontSize = 14;
    }
}
