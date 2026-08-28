namespace AgapeApps.EzraReader.Views;

internal sealed partial class ChapterListView : BaseContentView
{
    public event EventHandler<Chapter> ChapterSelected;

    public ChapterListView(IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {View}", nameof(ChapterListView));

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _listView.ItemSelected += OnItemSelected;
    }

    private void OnItemSelected(object _, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not Chapter chapter)
            return;

        ChapterSelected?.Invoke(this, chapter);
    }

    public async Task LoadData(Publication publication)
    {
        if (publication == null)
            return;

        Log.Information("{View}.{Method}({Publication})",
            nameof(ChapterListView),
            nameof(LoadData),
            publication);

        try
        {
            var chapters = await Mediator.Send(new ChapterListQuery(
                publication,
                bookNumber: null));

            Chapters = chapters ?? [];

            await Mediator.Publish(
                new PublicationSelectedNotification(publication));
        }
        catch (Exception ex)
        {
            Log.Error(ex,
                "{View}.{Method}({Publication}) failed.",
                nameof(ChapterListView),
                nameof(LoadData),
                publication);

            throw;
        }
    }

    public List<Chapter> Chapters
    {
        get => _listView.ItemsSource as List<Chapter> ?? [];
        set => _listView.ItemsSource = value;
    }
}