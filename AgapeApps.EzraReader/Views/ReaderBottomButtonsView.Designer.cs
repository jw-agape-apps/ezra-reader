namespace AgapeApps.EzraReader.Views;

internal sealed partial class ReaderBottomButtonsView
{
    private void InitializeComponent()
    {
        Content = new Grid
        {
            Padding = 5,
            ColumnDefinitions = Columns.Define(Star, Star),
            Children =
            {
                new HorizontalStackLayout
                    {
                        Spacing = 10,
                        Children =
                        {
                            _wordsPerMinuteView,
                            new Label { Text = "WPM" }
                                .CenterVertical()
                        }
                    }
                    .Column(0),

                new Button
                    {
                        Text = "Word Read",
                        WidthRequest = 160,
                        FontFamily = "Roboto",
                        CornerRadius = 10
                    }
                    .Column(1)
                    .CenterVertical()
                    .Assign(out _wordReadButton)
            }
       };
    }

    private WordsPerMinuteView _wordsPerMinuteView;
    private Button _wordReadButton;
}
