namespace AgapeApps.EzraReader.Views;

internal sealed partial class WordsPerMinuteView
{
    private void InitializeComponent()
    {
        Content = new Border
        {
            WidthRequest = 120,
            HeightRequest = 40,
            Stroke = Colors.Black,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            HorizontalOptions = LayoutOptions.Start,
            Content = new Grid
            {
                ColumnDefinitions = Columns.Define(40, 40, 40),
                HorizontalOptions = LayoutOptions.Center,
                Children =
                {
                    new SfEffectsView
                    {
                        Content = new Label { Text = "-", FontSize = 20 }.Center()
                    }
                    .Column(0)
                    .Assign(out _decreaseWPM),

                    new Label
                    {
                        FontSize = 20,
                        FontFamily = "Roboto"
                    }
                    .Column(1).Center()
                    .Assign(out _wordsPerMinuteLabel),

                    new SfEffectsView
                    {
                        Content = new Label { Text = "+", FontSize = 20 }.Center()
                    }
                    .Column(2)
                    .Assign(out _increaseWPM)
                }
            }
        };
    }

    private SfEffectsView _decreaseWPM;
    private SfEffectsView _increaseWPM;
    private Label _wordsPerMinuteLabel;
}
