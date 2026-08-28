namespace AgapeApps.EzraReader.Pages;

[QueryProperty(nameof(PublicationType), "PublicationType")]
[QueryProperty(nameof(Year), "Year")]
[QueryProperty(nameof(Publications), "Publications")]

internal sealed partial class SelectPublicationPage : BaseContentPage
{
    private readonly PublicationReadPopup _readPopup;

    public string? PublicationType { get; set; }
    public int Year { get; set; }
    public List<Publication> Publications { get; set; }

    public SelectPublicationPage(
        PublicationListView publicationListView,
        PublicationReadPopup readPopup) : base(null)
    {
        Log.Information("Initialize {Page}", nameof(SelectPublicationPage));

        _publicationListView = publicationListView;
        _readPopup = readPopup;

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _publicationListView.PublicationSelected += OnPublicationSelected;
    }

    public override Task LoadData()
    {
        // Data is provided through Shell navigation parameters
        return Task.CompletedTask;
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        UpdateTitle();
        LoadPublications();
    }

    private void UpdateTitle()
    {
        Title = $"{PublicationType ?? "Publications"} - {Year}";
    }

    private void LoadPublications()
    {
        if (Publications == null || Publications.Count == 0)
        {
            _publicationListView.Publications = [];
            return;
        }

        _publicationListView.Publications = Publications;
    }

    private void OnPublicationSelected(object _, Publication publication)
    {
        var processedPublication = _readPopup.ReadPublication(publication);
        if (processedPublication == null)
        {
            _readPopup.ShowPopup();
            return;
        }

        _readPopup.SkipPopup();
    }
}