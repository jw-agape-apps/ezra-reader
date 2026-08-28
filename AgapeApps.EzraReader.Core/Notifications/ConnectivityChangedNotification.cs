namespace AgapeApps.EzraReader.Core.Notifications;

public sealed class ConnectivityChangedNotification(bool isInternetAvailable) : INotification
{ 
    public bool IsInternetAvailable { get; } = isInternetAvailable;
}
