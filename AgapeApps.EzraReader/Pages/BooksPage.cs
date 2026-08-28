namespace AgapeApps.EzraReader.Pages;

internal sealed partial class BooksPage : BaseContentPage
{
    private readonly PublicationController _publicationController;

    private Publication _selectedPublication;
    private Chapter _selectedChapter;

    public BooksPage(
        PublicationListView publicationListView,
        ChapterListView chapterListView,
        PublicationDownloadView downloadView,
        ReaderBottomHeaderView readerBottomHeaderView,
        ReaderBottomButtonsView readerBottomButtonsView,
        PublicationController publicationController,
        IMediator mediator)
        : base(mediator)
    {
        Log.Information("Initialize {Page}", nameof(BooksPage));

        _bookListView = publicationListView;
        _chapterListView = chapterListView;
        _downloadView = downloadView;

        _readerBottomHeaderView = readerBottomHeaderView;
        _readerBottomButtonsView = readerBottomButtonsView;

        _publicationController = publicationController;

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _bookListView.PublicationSelected += OnPublicationSelected;

        _chapterListView.ChapterSelected += (sender, _) =>
        {
            if (sender is Chapter chapter)
                _selectedChapter = chapter;
        };

        _readerBottomHeaderView.CloseButtonClicked += (_, _) =>
        {
            _bottomSheet.Close();
        };

        _readerBottomButtonsView.WordReadButtonClicked += (_, _) =>
        {
            StartReader();
        };

        _downloadView.DownloadClicked += async (_, _) =>
        {
            await DownloadPublication();
        };
    }

    private async void OnPublicationSelected(object _, Publication publication)
    {
        _selectedPublication = publication;

        if (publication.EPubFileExists)
        {
            await ShowChapters(publication);
        }
        else
        {
            ShowDownload(publication);
        }

        _bottomSheet.Show();
    }

    private async Task ShowChapters(Publication publication)
    {
        await _chapterListView.LoadData(publication);

        _readerBottomButtonsView.IsVisible = true;
        _readerBottomHeaderView.Title =
            publication?.Title ?? "Publication";

        await SetBottomSheetContent(_chapterListView);
    }

    private async void ShowDownload(Publication publication)
    {
        var epubAvailability = await Mediator.Send(
            new PublicationEpubQuery(publication));

        if (epubAvailability.Availability == EpubAvailability.NotAvailable)
        {
            _downloadView.SetEpubAvailable(false);
        }
        else
        {
            _downloadView.Publication = publication;
            _downloadView.SetFileSize(120);

            _readerBottomButtonsView.IsVisible = false;
            _readerBottomHeaderView.Title =
                $"Download {publication?.Title}";
            _readerBottomHeaderView.SubTitle = "from jw.org";
        }

        await SetBottomSheetContent(_downloadView);
    }

    private async Task SetBottomSheetContent(View newView)
    {
        var oldView = _contentScroll.Content;

        if (oldView == null)
        {
            _contentScroll.Content = newView;
            return;
        }

        newView.Opacity = 0;
        newView.TranslationY = 20;

        _contentScroll.Content = newView;

        await Task.WhenAll(
            oldView.FadeTo(0, 120),
            oldView.TranslateTo(0, -20, 120),

            newView.FadeTo(1, 180),
            newView.TranslateTo(0, 0, 180)
        );
    }

    private async Task DownloadPublication()
    {
        if (_selectedPublication == null)
            return;

        try
        {
            _downloadView.SetDownloading();

            var progress = new Progress<double>(p =>
            {
                _downloadView.SetProgress(p);
            });

            await Mediator.Send(
                new DownloadPublicationCommand(_selectedPublication));

            _downloadView.SetDownloaded();

            await ShowChapters(_selectedPublication);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Download failed");
        }
    }

    private async Task StartReader()
    {
        if (_selectedPublication == null)
            return;

        int chapterNumber =
            _selectedChapter?.Number ??
            _selectedPublication.Chapters.FirstOrDefault()?.Number ??
            1;

        await _publicationController.RequestPublication(
            _selectedPublication,
            chapterNumber);

        await Shell.Current.GoToAsync(nameof(ReaderPage));
    }

    public override async Task LoadData()
    {
        try
        {
            Publications = await Mediator.Send(
                new PublicationCatalogQuery(Category.Books));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error loading book publications");
        }
    }

    public List<Publication> Publications
    {
        get => _bookListView.Publications;
        set => _bookListView.Publications = value ?? [];
    }
}