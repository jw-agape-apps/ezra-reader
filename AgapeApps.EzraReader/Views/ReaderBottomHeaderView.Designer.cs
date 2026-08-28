namespace AgapeApps.EzraReader.Views;

internal sealed partial class ReaderBottomHeaderView
{
    private void InitializeComponent()
    {
        Content = new Grid
        {
            ColumnDefinitions = Columns.Define(Star, 50),
            RowDefinitions = Rows.Define(Star, Auto),
            Children =
            {
                new IconButton(
                        new SyncFontIcon(SyncFontIcon.IconName.Cancel, 24))
                    .Row(0).Column(1)
                    .Assign(out _closeIconBorder),

                new VerticalStackLayout
                {
                    new Label
                    {
                        FontSize = 22,
                        FontAttributes = FontAttributes.Bold,
                        FontFamily = "Roboto"
                    }
                    .Assign(out _titleLabel),

                    new Label
                    {
                        FontSize = 18,
                        FontFamily = "Roboto"
                    }
                    .Assign(out _subTitleLabel)
                }
                .Row(0).Column(0),

                new HorizontalSeparator()
                    .Row(1).ColumnSpan(2)
            }
        };
    }

    private IconButton _closeIconBorder;
    private Label _titleLabel;
    private Label _subTitleLabel;
}
