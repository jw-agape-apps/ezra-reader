namespace AgapeApps.EzraReader.Helpers;

internal sealed class Bootstrapper
{
    private readonly IConnectivity _connectivity;
    private IMediator _mediator;

    public Bootstrapper(
        IConnectivity connectivity,
        IMediator mediator)
    {
        _connectivity = connectivity;
        _mediator = mediator;
    }

    public async Task Bootstrap()
    {
        _ = PublicationMetadataCache.GetAll();

        await LoadSettings();
    }

    private async Task LoadSettings()
    {
        Settings.ThemeIsDark = false;
        Settings.LanguageCode = LanguageCode.O;
        Settings.HasInternetConnection = _connectivity.NetworkAccess == NetworkAccess.Internet;
    }
}
