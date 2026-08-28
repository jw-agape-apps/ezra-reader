namespace AgapeApps.EzraReader.Controls;

internal sealed class IconButton : Border
{
    public event System.EventHandler Clicked;
    private IconLabel _baruchIcon = new();

    public IconButton()
    {
        WidthRequest = BorderHeight;
        HeightRequest = BorderHeight;
        IsVisible = true;
        StrokeThickness = 0;
        StrokeShape = new RoundRectangle
        {
            CornerRadius = 30
        };
        Content = new BaruchEffect
        {
            //HeightRequest = IconHeight,
            //WidthRequest = IconHeight,
            Content = _baruchIcon
        };

        var iconTapped = new TapGestureRecognizer();
        iconTapped.Tapped += (s, e) => Clicked?.Invoke(s, e);
        _baruchIcon.GestureRecognizers.Add(iconTapped);
    }

    public IconButton(IconDefinition iconDefinition) : this() =>
        IconDefinition = iconDefinition;

    public IconDefinition IconDefinition
    {
        get => _baruchIcon.IconDefinition;
        set
        {
            _baruchIcon.IconDefinition = value;
            BorderHeight = value.Size + 10;
            IconHeight = value.Size + 5;
            FontSize = value.Size;
        }
    }

    public double BorderHeight { get; set; } = 40;
    public double FontSize { get; set; } = 25;
    public double IconHeight { get; set; } = 30;
}
