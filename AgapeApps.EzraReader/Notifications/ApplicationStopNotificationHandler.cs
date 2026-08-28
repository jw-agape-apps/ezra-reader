namespace AgapeApps.EzraReader.Notifications;

internal sealed class ApplicationStopNotificationHandler : INotificationHandler<ApplicationStopNotification>
{
    private IMediator _mediator;

    public ApplicationStopNotificationHandler(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Handle(ApplicationStopNotification notification, CancellationToken cancellationToken)
    {
        Log.Information($"{GetType().Name}.{nameof(Handle)}()");

        //Helper.Helper.GlobalSettings.Save();

        //TODO: Send final events to the event broker
    }
}
