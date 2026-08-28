namespace AgapeApps.EzraReader.Pages;

internal sealed partial class SelectWatchtowerPage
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
                new Label { Text = "Public Edition", FontAttributes = FontAttributes.Bold },
                _publicEditionListView,

                new Label { Text = "Study Edition", FontAttributes = FontAttributes.Bold },
                _studyEditionListView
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
                            Content = _chapterListView
                        }.Row(1),

                    _readerBottomButtonsView
                    .Row(2)
                }
            }
        }.Assign(out _bottomSheet);
    }

    private SfBottomSheet _bottomSheet;
    private PublicationListView _publicEditionListView;
    private PublicationListView _studyEditionListView;
    private ChapterListView _chapterListView;

    private ReaderBottomHeaderView _readerBottomHeaderView;
    private ReaderBottomButtonsView _readerBottomButtonsView;
}