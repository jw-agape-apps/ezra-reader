namespace AgapeApps.EzraReader.Pages;

internal sealed partial class LiteraturePage : BaseContentPage
{
    public LiteraturePage(
        SelectPublicationYearView selectWatchtowerYearView,
        SelectPublicationYearView selectAwakeYearView,
        ReaderBottomHeaderView readerBottomHeaderView,
        ReaderBottomButtonsView readerBottomButtonsView,
        IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {Page}", nameof(LiteraturePage));

        _selectWatchtowerYearView = selectWatchtowerYearView;
        _selectAwakeYearView = selectAwakeYearView;
        _readerBottomHeaderView = readerBottomHeaderView;
        _readerBottomButtonsView = readerBottomButtonsView;

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        Title = "Literature";

        _selectWatchtowerYearView.SelectedPublications += OnPublicationsSelected;
        _selectAwakeYearView.SelectedPublications += OnPublicationsSelected;

        _readerBottomHeaderView.CloseButtonClicked += (_, _) =>
        {
            _bottomSheet?.Close();
        };
    }

    private async void OnPublicationsSelected(object sender, List<Publication> publications)
    {
        await NavigateToPublicationPage(publications);
    }

    public override async Task LoadData()
    {
        try
        {
            await _selectWatchtowerYearView.LoadData(PublicationType.WatchtowerPublic);
            await _selectAwakeYearView.LoadData(PublicationType.Awake);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error loading literature publications");
        }
    }

    private async Task NavigateToPublicationPage(List<Publication> publications)
    {
        if (publications.Count == 0)
            return;

        var firstPublication = publications.First();

        var publicationType = firstPublication.PublicationType;
        int year = firstPublication.Issue?.year ?? DateTime.Now.Year;

        if (publicationType == PublicationType.WatchtowerStudy)
        {
            await Shell.Current.GoToAsync(nameof(SelectWatchtowerPage), new Dictionary<string, object>
            {
                ["Year"] = year,
                ["Publications"] = publications
            });

            return;
        }

        await Shell.Current.GoToAsync(nameof(SelectPublicationPage), new Dictionary<string, object>
        {
            ["PublicationType"] = publicationType,
            ["Year"] = year,
            ["Publications"] = publications
        });
    }

    private List<Publication> BrochurePublications
    {
        get => _brochurePublicationListView.ItemsSource as List<Publication> ?? [];
        set => _brochurePublicationListView.ItemsSource = value;
    }
}