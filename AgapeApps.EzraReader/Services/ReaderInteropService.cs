namespace AgapeApps.EzraReader.Services;

public class ReaderInteropService
{
    public event Action RestartRequested;

    public void NotifyRestartTimer()
    {
        RestartRequested?.Invoke();
    }
}
