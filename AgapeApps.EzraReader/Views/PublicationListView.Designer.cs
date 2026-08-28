namespace AgapeApps.EzraReader.Views;

internal sealed partial class PublicationListView
{
    private void InitializeComponent()
    {
        _collectionView = new CollectionView
        {
            SelectionMode = SelectionMode.Single,
            ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical),
            ItemTemplate = new DataTemplate(CreateItemTemplate),
            BackgroundColor = Colors.Transparent
        };

        Content = new Grid
        {
            Children =
            {
                new Border
                {
                    BackgroundColor = Themes.GetColor(ThemeKey.BackgroundColor),
                    Margin = new Thickness(20,10),
                    StrokeThickness = 0,
                    Content = _collectionView
                }
            }
        };
    }

    private View CreateItemTemplate()
    {
        return new Grid
        {
            HeightRequest = 76,                 // iets meer ruimte
            Padding = new Thickness(12, 0),      // WOL spacing
            ColumnSpacing = 12,
            ColumnDefinitions = Columns.Define(52, Star, 60, 20),
            Children =
            {
                // COVER
                new Border
                {
                    StrokeThickness = 0,
                    StrokeShape = new RoundRectangle { CornerRadius = 6 },
                    Content = new Image
                    {
                        WidthRequest = 40,
                        HeightRequest = 52,
                        Aspect = Aspect.AspectFill,
                        VerticalOptions = LayoutOptions.Center
                    }
                    .Bind(Image.SourceProperty, static (Publication p) => p.ImageUrlFallback),
                }
                .Column(0),

                // TITLE + SYMBOL
                new Label
                {
                    FontFamily = "Roboto-Regular",
                    FontSize = 16,
                    VerticalOptions = LayoutOptions.Center,
                    LineBreakMode = LineBreakMode.TailTruncation,
                    TextColor = Themes.GetColor(ThemeKey.PrimaryTextColor)
                }
                .Column(1)
                .Bind(Label.TextProperty, static (Publication p) => p.TitleType),

                // YEAR
                new Label
                {
                    FontFamily = "Roboto-Regular",
                    FontSize = 14,
                    HorizontalTextAlignment = TextAlignment.End,
                    VerticalOptions = LayoutOptions.Center,
                    TextColor = Themes.GetColor(ThemeKey.SecondaryTextColor)
                }
                .Column(2)
                .Bind(Label.TextProperty, static (Publication p) => p.YearText),

                // CHEVRON
                new Label
                {
                    Text = "›",
                    FontSize = 22,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.End,
                    TextColor = Colors.Gray
                }
                .Column(3),

                // DIVIDER 
                new BoxView
                {
                    HeightRequest = 1,
                    Margin = new Thickness(52,0,0,0),
                    BackgroundColor = Color.FromArgb("#E3E3E3"),
                    VerticalOptions = LayoutOptions.End
                }
                .ColumnSpan(4)
            }
        };
    }
}