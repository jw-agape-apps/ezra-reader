namespace AgapeApps.EzraReader.Views;

internal sealed partial class SelectPublicationYearView : BaseContentView
{
    public event EventHandler<List<Publication>> SelectedPublications;

    private readonly Dictionary<int, List<Publication>> _publications = new();

    public SelectPublicationYearView(IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {View}", nameof(SelectPublicationYearView));

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _yearListView.ItemSelected += OnYearSelected;
    }

    private void OnYearSelected(object _, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not Year year)
            return;

        if (!_publications.TryGetValue(year.Value, out var publications))
            return;

        SelectedPublications?.Invoke(this, publications);
    }

    public async Task LoadData(PublicationType publicationType)
    {
        _publications.Clear();

        var publications = await LoadPublications(publicationType);

        if (publications == null || publications.Count == 0)
        {
            YearList = [];
            return;
        }

        BuildYearIndex(publications);

        YearList = _publications.Keys
            .OrderByDescending(y => y)
            .Select(y => new Year(y))
            .ToList();
    }

    private async Task<List<Publication>> LoadPublications(PublicationType publicationType)
    {
        var result = new List<Publication>();

        switch (publicationType)
        {
            case PublicationType.Awake:

                var awakes = await Mediator.Send(new PublicationListQuery(
                    PublicationType.Awake));

                if (awakes != null)
                    result.AddRange(awakes);

                break;

            case PublicationType.WatchtowerPublic:
            case PublicationType.WatchtowerStudy:

                var publicEditions = await Mediator.Send(new PublicationListQuery(
                    PublicationType.WatchtowerPublic));

                if (publicEditions != null)
                    result.AddRange(publicEditions);

                var studyEditions = await Mediator.Send(new PublicationListQuery(
                    PublicationType.WatchtowerStudy));

                if (studyEditions != null)
                    result.AddRange(studyEditions);

                break;
        }

        return result;
    }

    private void BuildYearIndex(IEnumerable<Publication> publications)
    {
        foreach (var publication in publications
                     .Where(p => p.Issue != null)
                     .OrderByDescending(p => p.Issue.year))
        {
            var year = publication.Issue.year;

            if (!_publications.TryGetValue(year, out var list))
            {
                list = new List<Publication>();
                _publications[year] = list;
            }

            list.Add(publication);
        }
    }

    private List<Year> YearList
    {
        get => _yearListView.ItemsSource as List<Year> ?? [];
        set => _yearListView.ItemsSource = value;
    }

    private sealed class Year
    {
        public int Value { get; }

        public Year(int value)
        {
            Value = value;
        }

        public override string ToString() => Value.ToString();
    }
}