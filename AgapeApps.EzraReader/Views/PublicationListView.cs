namespace AgapeApps.EzraReader.Views;

using Microsoft.Maui.Controls;

internal sealed partial class PublicationListView : BaseContentView
{
    public event EventHandler<Publication> PublicationSelected;

    private CollectionView _collectionView;

    public PublicationListView(IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {View}", nameof(PublicationListView));

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _collectionView.SelectionChanged += OnSelectionChanged;
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Publication publication)
            return;

        try
        {
            await Mediator.Publish(
                new PublicationSelectedNotification(publication));
        }
        catch (Exception ex)
        {
            Log.Error(ex,
                "{View}.{Method} mediator publish failed.",
                nameof(PublicationListView),
                nameof(OnSelectionChanged));
        }

        PublicationSelected?.Invoke(this, publication);
    }

    public List<Publication> Publications
    {
        get => _collectionView.ItemsSource as List<Publication> ?? [];
        set => _collectionView.ItemsSource = value;
    }
}