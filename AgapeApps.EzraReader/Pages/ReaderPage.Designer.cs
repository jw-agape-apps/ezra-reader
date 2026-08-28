namespace AgapeApps.EzraReader.Pages;

internal sealed partial class ReaderPage
{
    private void InitializeComponent()
    {
        Content = new Grid
        {
            RowDefinitions = Rows.Define(Star, 90),
            Children =
            {
                ReaderBorder.Create(new Border
                {
                    StrokeThickness = 0,
                    BackgroundColor = Colors.Transparent,
                    Stroke = null,
                    StrokeShape = new RoundRectangle { CornerRadius = 10 },
                    Content = new BlazorWebView
                        {
                            HostPage = "wwwroot/index.html",
                        }
                        .Assign(out _blazorWebView)
                        .Invoke(bwv =>
                        {
                            bwv.RootComponents.Add(new RootComponent
                            {
                                Selector = "#app",
                                ComponentType = typeof(Routes)
                            });
                        })
                }),

                RunningContent()
                    .Row(1)
            }
        };
    }

    private View RunningContent() => new VerticalStackLayout
    {
        new SfLinearProgressBar
            {
                IsVisible = false,
                HeightRequest = 4,
                Minimum = 0,
                Maximum = 100,
            }
            .Margin(new Thickness(20, 0, 20, 0))
            .Assign(out _progressBar),

        new Grid
        {
            ColumnSpacing = 5,
            Margin = new Thickness(20, 10, 10, 0),
            RowDefinitions = Rows.Define(Auto, Auto),
            ColumnDefinitions = Columns.Define(Auto, 80, Star, 80),
            Children =
            {
                new Label { Text = "Speed" }
                    .Row(0).Column(0),
                new HorizontalStackLayout
                    {
                        new Label()
                        .Assign(out _wpmValueLabel),
                        new Label { Text = " WPM" }
                    }
                    .Row(0).Column(1),
                new Slider
                    {
                        Minimum = 100,
                        Maximum = 1000,
                    }
                    .Row(0).Column(2)
                    .Assign(out _wpmSlider),

                new Label { Text = "Font" }
                    .Row(1) .Column(0),
                new HorizontalStackLayout
                    {
                        new Label()
                            .Assign(out _fontSizeLabel),
                        new Label { Text = " px" }
                    }
                    .Row(1).Column(1),
                new Slider
                    {
                        Minimum = 18,
                        Maximum = 100,
                    }
                    .Row(1).Column(2)
                    .Assign(out _fontSizeSlider),

                new IconButton(
                        new SyncFontIcon(SyncFontIcon.IconName.Play, 20))
                    .Column(3).RowSpan(2)
                    .Margin(new Thickness(10, 0, 0, 0))
                    .Assign(out _toggleButton)
            }
        },
    };

    private View CompletedContent() => new VerticalStackLayout
    {
        new Grid
        {
            new Label { Text = "Completed Content" }
        }
    };

    private BlazorWebView _blazorWebView;
    private SfLinearProgressBar _progressBar;
    private Slider _fontSizeSlider;
    private Slider _wpmSlider;
    private Label _wpmValueLabel;
    private Label _fontSizeLabel;
    private IconButton _toggleButton;
}
