namespace AgapeApps.EzraReader.Pages;

[QueryProperty(nameof(Year), "Year")]
[QueryProperty(nameof(Publications), "Publications")]

internal sealed partial class SelectWatchtowerPage : BaseContentPage
{
    private readonly PublicationController _publicationController;
    private readonly PublicationReadPopup _readPopup;

    private Publication _selectedPublication;
    private Chapter _selectedChapter;

    public int Year { get; set; }
    public List<Publication> Publications { get; set; }

    public SelectWatchtowerPage(
        PublicationListView publicEditionListView,
        PublicationListView studyEditionListView,
        ChapterListView chapterListView,
        ReaderBottomHeaderView readerBottomHeaderView,
        ReaderBottomButtonsView readerBottomButtonsView,
        PublicationController publicationController,
        PublicationReadPopup readPopup) : base(null)
    {
        Log.Information("Initialize {Page}", nameof(SelectWatchtowerPage));

        _publicEditionListView = publicEditionListView;
        _studyEditionListView = studyEditionListView;
        _chapterListView = chapterListView;
        _readerBottomHeaderView = readerBottomHeaderView;
        _readerBottomButtonsView = readerBottomButtonsView;

        _publicationController = publicationController;
        _readPopup = readPopup;

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _publicEditionListView.PublicationSelected += OnPublicationSelected;
        _studyEditionListView.PublicationSelected += OnPublicationSelected;

        _chapterListView.ChapterSelected += (sender, _) =>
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

    public override Task LoadData()
    {
        Log.Information("{Page}.{Method}", nameof(SelectWatchtowerPage), nameof(LoadData));
        return Task.CompletedTask;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        Title = $"{Year}";

        if (Publications == null)
            return;

        PublicEditions = Publications
            .Where(p => p.PublicationType == PublicationType.WatchtowerPublic)
            .ToList();

        StudyEditions = Publications
            .Where(p => p.PublicationType == PublicationType.WatchtowerStudy)
            .ToList();
    }

    private async void OnPublicationSelected(object _, Publication publication)
    {
        _selectedPublication = publication;

        UpdateHeader(publication);

        await _chapterListView.LoadData(publication);

        _bottomSheet.Show();
    }

    private void StartReader()
    {
        if (_selectedPublication == null)
            return;

        var publication = _readPopup.ReadPublication(_selectedPublication);

        if (publication == null)
        {
            _readPopup.ShowPopup();
            return;
        }

        _readPopup.SkipPopup();
    }

    private async Task NavigateToReader()
    {
        if (_selectedPublication == null)
            return;

        int chapterNumber =
            _selectedChapter?.Number ??
            _selectedPublication.Chapters.FirstOrDefault()?.Number ??
            1;

        _publicationController.RequestPublication(_selectedPublication, chapterNumber);

        await Shell.Current.GoToAsync(nameof(ReaderPage));
    }

    private void UpdateHeader(Publication publication)
    {
        _readerBottomHeaderView.Title = publication?.Title ?? string.Empty;
    }

    private List<Publication> PublicEditions
    {
        get => _publicEditionListView.Publications ?? [];
        set => _publicEditionListView.Publications = value;
    }

    private List<Publication> StudyEditions
    {
        get => _studyEditionListView.Publications ?? [];
        set => _studyEditionListView.Publications = value;
    }
}