namespace AgapeApps.EzraReader.Views;

internal sealed partial class PublicationDownloadView
{
    private Border _downloadButton;
    private Label _downloadLabel;
    private ActivityIndicator _progress;

    private void InitializeComponent()
    {
        Content = new Grid
        {
            Padding = 24,
            ColumnDefinitions = Columns.Define(80, Star, Auto),
            ColumnSpacing = 16,
            Margin = new Thickness(0,20,0,0),
            Children =
            {
                // image
                new Border
                {
                    StrokeThickness = 0,
                    StrokeShape = new RoundRectangle
                    {
                        CornerRadius = 6
                    },

                    Content = new Image
                    {
                        WidthRequest = 70,
                        HeightRequest = 90,
                        Aspect = Aspect.AspectFill
                    }
                    .Assign(out _imageUrlFallback)
                }
                .Column(0),

                // title + language
                new VerticalStackLayout
                {
                    Spacing = 6,
                    VerticalOptions = LayoutOptions.Center,
                    Children =
                    {
                        new Label
                        {
                            FontSize = 18,
                            FontAttributes = FontAttributes.Bold
                        }
                        .Assign(out _titleLabel),

                        new Label
                        {
                            FontSize = 14,
                            TextColor = Colors.Gray
                        }
                        .Assign(out _languageCodeLabel)
                    }
                }
                .Column(1),

                // download button
                new Border
                {
                    StrokeThickness = 0,
                    StrokeShape = new RoundRectangle
                    {
                        CornerRadius = 10
                    },
                    BackgroundColor = Color.FromArgb("#F3F3F3"),

                    Content = new Grid
                    {
                        Padding = new Thickness(18,14),
                        ColumnDefinitions = Columns.Define(Auto, Star, Auto),

                        Children =
                        {
                            new Label
                            {
                                Text = "⬇",
                                FontSize = 18,
                                VerticalOptions = LayoutOptions.Center
                            }
                            .Column(0),

                            new Label
                            {
                                FontSize = 16,
                                VerticalOptions = LayoutOptions.Center
                            }
                            .Assign(out _downloadLabel)
                            .Column(1),

                            new ActivityIndicator
                            {
                                IsVisible = false,
                                IsRunning = false
                            }
                            .Assign(out _progress)
                            .Column(2)
                        }
                    }
                }
                .Column(2)
                .Assign(out _downloadButton),

                new Label()
                .Column(2)
                .Assign(out _epubUnavailableLabel)
            }
        };
    }

    private Label _headerLabel;
    private Image _imageUrlFallback;
    private Label _titleLabel;
    private Label _languageCodeLabel;
    private Label _epubUnavailableLabel;
}