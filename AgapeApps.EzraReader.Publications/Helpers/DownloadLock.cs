namespace AgapeApps.EzraReader.Publications.Helpers;

internal sealed class DownloadLock
{
    private readonly HashSet<PublicationType> _activeDownloads = [];

    public bool TryStart(PublicationType publication)
    {
        lock (_activeDownloads)
        {
            if (_activeDownloads.Contains(publication))
                return false;

            _activeDownloads.Add(publication);
            return true;
        }
    }

    public void Complete(PublicationType publication)
    {
        lock (_activeDownloads)
        {
            _activeDownloads.Remove(publication);
        }
    }
}