namespace AgapeApps.EzraReader.Publications.Notifications;

public sealed class PublicationSelectedNotification(
    Publication publication) 
    : INotification
{
    public Publication Publication { get; } = publication;
}

internal sealed class PublicationSelectedNotificationHandler(
    CacheWarmupService cacheWarmupService,
    ReadProcessor readProcessor) 
    : INotificationHandler<PublicationSelectedNotification>
{
    public async Task Handle(PublicationSelectedNotification notification, CancellationToken cancellationToken)
    {
        await cacheWarmupService.Warmup(Settings.LanguageCode);

        await readProcessor.ProcessReadAsync(notification.Publication);
    }
}