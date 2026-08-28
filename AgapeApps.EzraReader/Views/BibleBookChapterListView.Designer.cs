namespace AgapeApps.EzraReader.Views;

internal sealed partial class BibleBookChapterListView
{
    private void InitializeComponent()
    {
        Content = new Grid
        {
            new ListBorder
            {
                BackgroundColor = Themes.GetColor(ThemeKey.BackgroundColor),
                Margin = 20,
                Content = new ListView
                {
                    RowHeight = 35,
                    SeparatorVisibility = SeparatorVisibility.None,
                    SelectionMode = ListViewSelectionMode.Single,
                    VerticalOptions = LayoutOptions.Fill,
                    SeparatorColor = Colors.Gray,
                    ItemTemplate = new DataTemplate(() => new ViewCell
                    {
                        View = new StackLayout
                        {
                            Spacing = 0,
                            Children =
                            {
                                new Grid
                                {
                                    ColumnDefinitions = Columns.Define(Auto, Auto, Auto, Star),
                                    RowDefinitions = Rows.Define(Auto, Auto, Auto),
                                    ColumnSpacing = 0,
                                    HeightRequest = 72,
                                    RowSpacing = 0,
                                    Children =
                                    {
                                        new Label
                                        {
                                            Margin = new Thickness(0, 13, 0, 0),
                                            FontFamily = "Roboto-Regular",
                                            FontSize = 16,
                                            HeightRequest = 24,
                                            TextColor = Themes.GetColor(ThemeKey.PrimaryTextColor),
                                        }
                                        .Column(1).ColumnSpan(3)
                                        .Bind(Label.TextProperty, static (Chapter p) => p.Title),

                                        new Label
                                        {
                                            Margin = new Thickness(0, 0, 0, 14),
                                            FontFamily = "Roboto-Regular",
                                            FontSize = 14,
                                            HeightRequest = 21,
                                            TextColor = Themes.GetColor(ThemeKey.SecondaryTextColor),
                                        }
                                        .Row(1).Column(1)
                                        .Bind(Label.TextProperty, static (Chapter p) => p.Number),

                                        new Label
                                        {
                                            Margin = new Thickness(24, 0, 0, 14),
                                            FontFamily = "Roboto-Regular",
                                            FontSize = 14,
                                            HeightRequest = 21,
                                            TextColor = Themes.GetColor(ThemeKey.SecondaryTextColor),
                                            IsVisible = false
                                        }
                                        .Row(1).Column(2),

                                        new IconLabel(
                                            new SyncFontIcon(SyncFontIcon.IconName.KeyboardRightArrow, 20))
                                        .RowSpan(3).Column(3),

                                        new HorizontalSeparator()
                                        .Row(2).ColumnSpan(4)
                                    }
                                }
                            }
                        }
                    })
                }
                .Assign(out _listView),
            }
        };
    }

    private sealed class BibleBookChapterGrid : Grid
    {
        public BibleBookChapterGrid()
        {
            ColumnDefinitions = Columns.Define(60, Star, 80, 80);
            Margin = new Thickness(8);
        }
    }

    ListView _listView;
}
