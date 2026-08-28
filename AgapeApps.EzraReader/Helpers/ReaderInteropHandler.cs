namespace AgapeApps.EzraReader.Helpers;

public sealed class ReaderInteropHandler
{
    [JSInvokable("RestartTimer")]
    public void RestartTimer()
    {
        Console.WriteLine("Timer restart vanuit MAUI");
        // Hier roep je evt. logica aan in je Razor component
    }
}
