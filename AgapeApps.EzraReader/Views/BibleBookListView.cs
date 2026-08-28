namespace AgapeApps.EzraReader.Views;

internal sealed partial class BibleBookListView : BaseContentView
{
    public event EventHandler<Book> BookSelected;

    public BibleBookListView(IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {View}", nameof(BibleBookListView));

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _listView.ItemSelected += OnItemSelected;
    }

    private void OnItemSelected(object _, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not Book book)
            return;

        BookSelected?.Invoke(this, book);
    }

    public List<Book> Books
    {
        get => _listView.ItemsSource as List<Book> ?? [];
        set => _listView.ItemsSource = value;
    }
}