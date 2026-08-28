namespace AgapeApps.EzraReader.Pages;

internal sealed partial class LiteraturePage
{
    private void InitializeComponent()
    {
        Content = new SfBottomSheet
        {
            HalfExpandedRatio = DeviceInfo.Platform == DevicePlatform.Android ? 0.5 : 0.6,
            FullExpandedRatio = 0.9,
            CollapsedHeight = 180,
            CornerRadius = new CornerRadius(10, 10, 0, 0),
            ContentPadding = new Thickness(16, 16, 16, 0),
            Content = new VerticalStackLayout
            {
                new SfTabView
                {
                    TabBarHeight = 40,
                    TabBarBackground = Colors.LightGray,
                    TabBarPlacement = TabBarPlacement.Top,
                    Items =
                    {
                        new SfTabItem
                        {
                            Header = "Watchtower",
                            Content = _selectWatchtowerYearView,
                        }.Assign(out _watchtowerTabItem),
                        new SfTabItem
                        {
                            Header = "Awake",
                            Content = _selectAwakeYearView,
                        }.Assign(out _awakeTabItem),
                        new SfTabItem
                        {
                            Header = "Brochures",
                            Content = new VerticalStackLayout
                            {
                                new ListView
                                    {
                                        HeightRequest = 300
                                    }
                                    .Assign(out _brochurePublicationListView)
                            }
                        }.Assign(out _brochuresTabItem),
                    }
                }
            },
            BottomSheetContent = new Grid
            {
                RowDefinitions = Rows.Define(Auto, Star, 80),
                Children =
                {
                    _readerBottomHeaderView
                    .Row(0),

                    // Scroll Content
                    new ScrollView
                    {
                        Content = new VerticalStackLayout
                        {
                            Spacing = 5,
                            Children =
                            {
                                // CHAPTERS
                            }
                        }
                    }.Row(1),

                    _readerBottomButtonsView
                    .Row(2)
                }
            }
        }.Assign(out _bottomSheet);
    }

    private SfBottomSheet _bottomSheet;
    private SfTabItem _watchtowerTabItem;
    private SfTabItem _awakeTabItem;
    private SfTabItem _brochuresTabItem;

    private SelectPublicationYearView _selectWatchtowerYearView;
    private SelectPublicationYearView _selectAwakeYearView;

    private ListView _brochurePublicationListView;
    private ReaderBottomHeaderView _readerBottomHeaderView;
    private ReaderBottomButtonsView _readerBottomButtonsView;
}
