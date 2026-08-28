namespace AgapeApps.EzraReader.Pages;

internal sealed partial class BiblePage : BaseContentPage
{
    private readonly PublicationController _publicationController;
    private readonly PublicationReadPopup _readPopup;

    private Publication _publication;
    private Chapter _selectedChapter;

    public BiblePage(
        BibleBookListView hebrewAramaicScripturesListView,
        BibleBookListView christianGreekScripturesListView,
        BibleBookChapterListView bookChapterListView,
        ReaderBottomHeaderView readerBottomHeaderView,
        ReaderBottomButtonsView readerBottomButtonsView,
        PublicationController publicationController,
        PublicationReadPopup readPopup,
        IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {Page}", nameof(BiblePage));

        _hebrewAramaicScripturesListView = hebrewAramaicScripturesListView;
        _christianGreekScripturesListView = christianGreekScripturesListView;
        _bookChapterListView = bookChapterListView;
        _readerBottomHeaderView = readerBottomHeaderView;
        _readerBottomButtonsView = readerBottomButtonsView;

        _publicationController = publicationController;
        _readPopup = readPopup;

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _hebrewAramaicScripturesListView.BookSelected += OnBookSelected;
        _christianGreekScripturesListView.BookSelected += OnBookSelected;

        _bookChapterListView.ChapterSelected += (sender, _) =>
        {
            if (sender is Chapter chapter)
                _selectedChapter = chapter;
        };

        _readerBottomHeaderView.CloseButtonClicked += (_, _) =>
        {
            _bottomSheet?.Close();
        };

        _readerBottomButtonsView.WordReadButtonClicked += (_, _) =>
        {
            StartReader();
        };

        _readPopup.Closed += async (_, _) =>
        {
            await NavigateToReader();
        };
    }

    private async void OnBookSelected(object _, Book book)
    {
        UpdateHeader(book);

        await _bookChapterListView.LoadData(_publication, book.Number);

        _bottomSheet.Show();
    }

    private void StartReader()
    {
        if (_publication == null)
            return;

        var publication = _readPopup.ReadPublication(_publication);

        if (publication == null)
        {
            _readPopup.ShowPopup();
            return;
        }

        _readPopup.SkipPopup();
    }

    private async Task NavigateToReader()
    {
        if (_publication == null)
            return;

        int chapterNumber =
            _selectedChapter?.Number ??
            _publication.Chapters.FirstOrDefault()?.Number ??
            1;

        _publicationController.RequestPublication(_publication, chapterNumber);

        await Shell.Current.GoToAsync(nameof(ReaderPage));
    }

    public override async Task LoadData()
    {
        try
        {
            _publication = await Mediator.Send(new PublicationSingleQuery(
                id: PublicationID.Empty,
                publicationType: PublicationType.NewWorldTranslation));

            if (_publication == null)
                return;

            var books = await Mediator.Send(new BookListQuery(
                _publication.ID));

            if (books == null)
                return;

            HebrewAramaicScriptures = books;
            ChristianGreekScriptures = books;

            await Mediator.Publish(
                new PublicationSelectedNotification(new()
                {
                    LanguageCode = Settings.LanguageCode,
                    PublicationType = PublicationType.NewWorldTranslation,
                    Issue = null
                }));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to load Bible publication");
        }
    }

    private void UpdateHeader(Book book)
    {
        _readerBottomHeaderView.Title = book?.Title ?? string.Empty;
    }

    public List<Book> HebrewAramaicScriptures
    {
        get => _hebrewAramaicScripturesListView.Books ?? [];
        set => _hebrewAramaicScripturesListView.Books =
            value.Where(b => b.Number < 40).ToList();
    }

    public List<Book> ChristianGreekScriptures
    {
        get => _christianGreekScripturesListView.Books ?? [];
        set => _christianGreekScripturesListView.Books =
            value.Where(b => b.Number >= 40).ToList();
    }
}