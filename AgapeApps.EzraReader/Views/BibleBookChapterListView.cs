namespace AgapeApps.EzraReader.Views;

internal sealed partial class BibleBookChapterListView : BaseContentView
{
    public event EventHandler<Chapter> ChapterSelected;

    public BibleBookChapterListView(IMediator mediator) : base(mediator)
    {
        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _listView.ItemSelected += OnItemSelected;
    }

    private void OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not Chapter chapter)
            return;

        ChapterSelected?.Invoke(this, chapter);
    }

    public async Task LoadData(Publication publication, int bookNumber)
    {
        if (publication == null)
            return;

        Log.Information("{View}.{Method}({Publication})",
            nameof(BibleBookChapterListView),
            nameof(LoadData),
            publication);

        try
        {
            var chapters = await Mediator.Send(new ChapterListQuery(
                publication,
                bookNumber: bookNumber));

            Chapters = chapters ?? [];
        }
        catch (Exception ex)
        {
            Log.Error(ex,
                "{View}.{Method}({Publication}) failed.",
                nameof(BibleBookChapterListView),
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