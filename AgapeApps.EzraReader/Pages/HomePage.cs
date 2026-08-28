namespace AgapeApps.EzraReader.Pages;

internal sealed partial class HomePage : BaseContentPage
{
    private readonly IConnectivity _connectivity;

    public HomePage(
        IConnectivity connectivity,
        IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {Page}", nameof(HomePage));

        _connectivity = connectivity;

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _connectivity.ConnectivityChanged += OnConnectivityChanged;
    }

    private async void OnConnectivityChanged(object _, ConnectivityChangedEventArgs e)
    {
        try
        {
            bool isInternetAvailable = e.NetworkAccess == NetworkAccess.Internet;

            await Mediator.Publish(
                new ConnectivityChangedNotification(isInternetAvailable));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to handle connectivity change.");
        }
    }

    public override Task LoadData()
    {
        // Home page currently has no data to load
        return Task.CompletedTask;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _connectivity.ConnectivityChanged -= OnConnectivityChanged;
    }
}