namespace AgapeApps.EzraReader.Pages;

internal abstract class BaseContentPage(IMediator mediator) : ContentPage
{
    public System.EventHandler PageLoaded;
    protected IMediator Mediator { get; } = mediator;

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        try
        {
            await LoadData();
            PageLoaded?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Page load failed");
        }
    }

    public abstract Task LoadData();
}
