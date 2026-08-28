namespace AgapeApps.EzraReader.Core.Notifications;

public sealed class ApplicationStartNotification(bool isInternetAvailable) : INotification
{
    public bool IsInternetAvailable { get; } = isInternetAvailable;
}
