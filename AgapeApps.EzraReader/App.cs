namespace AgapeApps.EzraReader;

internal sealed class App(AppShell appShell, IMediator mediator) : Application
{
    protected override Window CreateWindow(IActivationState activationState)
    {
        Log.Information($"{GetType().Name}.{nameof(CreateWindow)}()");

        var window = new Window
        {
            Title = "EzraReader",
            FlowDirection = FlowDirection.LeftToRight,
            Page = appShell,
        };
        return window;
    }

    protected async override void OnStart()
    {
        Log.Information($"{GetType().Name}.{nameof(OnStart)}()");

        //TODO: get the internet connection setting
        Settings.HasInternetConnection = true;

        await mediator.Publish(new ApplicationStartNotification(isInternetAvailable: true));
        base.OnStart();
    }

    protected async override void CleanUp()
    {
        await mediator.Publish(new ApplicationStopNotification());
        base.CleanUp();
    }
}
