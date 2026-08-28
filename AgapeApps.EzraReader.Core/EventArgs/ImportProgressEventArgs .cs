namespace AgapeApps.EzraReader.Core.EventArgs;

public sealed class ImportProgressEventArgs(string message, int percentComplete = -1) : System.EventArgs
{
    public string Message { get; } = message;
    public int PercentComplete { get; } = percentComplete;
}
