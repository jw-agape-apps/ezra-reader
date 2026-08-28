namespace AgapeApps.EzraReader.Pages;

internal sealed partial class BooksPage
{
    private void InitializeComponent()
    {
        Content = new SfBottomSheet
        {
            HalfExpandedRatio =
                DeviceInfo.Platform == DevicePlatform.Android ? 0.5 : 0.6,
            FullExpandedRatio = 0.9,
            CollapsedHeight = 180,
            CornerRadius = new CornerRadius(10, 10, 0, 0),
            ContentPadding = new Thickness(16, 16, 16, 0),
            
            Content = _bookListView,

            BottomSheetContent = new Grid
            {
                RowDefinitions = Rows.Define(Auto, Star, 80),
                Children =
                {
                    _readerBottomHeaderView
                        .Row(0),

                    new ScrollView
                    {
                        Content = _chapterListView
                    }
                    .Assign(out _contentScroll)
                    .Row(1),

                    _readerBottomButtonsView
                        .Row(2)
                }
            }

        }.Assign(out _bottomSheet);
    }

    private SfBottomSheet _bottomSheet;

    private PublicationListView _bookListView;
    private ChapterListView _chapterListView;
    private PublicationDownloadView _downloadView;

    private ReaderBottomHeaderView _readerBottomHeaderView;
    private ReaderBottomButtonsView _readerBottomButtonsView;

    private ScrollView _contentScroll;
}