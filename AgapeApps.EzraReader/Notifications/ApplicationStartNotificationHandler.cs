namespace AgapeApps.EzraReader.Notifications;

internal sealed class ApplicationStartNotificationHandler : INotificationHandler<ApplicationStartNotification>
{
    private readonly Bootstrapper _bootstrapper;
    private readonly HomePage _homePage;
    private readonly IMediator _mediator;

    public ApplicationStartNotificationHandler(
        Bootstrapper bootstrapper,
        HomePage homePage,
        IMediator mediator)
    {
        _bootstrapper = bootstrapper;
        _homePage = homePage;
        _mediator = mediator;
    }

    public async Task Handle(ApplicationStartNotification notification, CancellationToken cancellationToken)
    {
        Log.Information($"{GetType().Name}.{nameof(Handle)}()");

        if (!Context.ApplicationStarted)
        {
            Context.ApplicationStarted = true;

            //Read settings and congregation
            await _bootstrapper.Bootstrap();

            await _homePage.LoadData();
        }
    }
}
