namespace AgapeApps.EzraReader.Views.Popups;

internal abstract class BasePopupView
{
    public event EventHandler Closed;
    protected ReaderPopup ReaderPopup;

    public BasePopupView()
    {
        ReaderPopup = new ReaderPopup();
    }

    public virtual void ShowPopup()
    {
        Log.Information($"{GetType().Name}.{nameof(ShowPopup)}()");
        try
        {
            if (ReaderPopup != null && !ReaderPopup.IsOpen)
            {
                ReaderPopup.Show();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while showing ReaderPopup");
        }
    }

    protected virtual void HidePopup()
    {
        Log.Information($"{GetType().Name}.{nameof(HidePopup)}()");
        if (ReaderPopup != null && ReaderPopup.IsOpen)
        {
            Closed?.Invoke(this, EventArgs.Empty);
            ReaderPopup.Dismiss();
        }
    }

    public void SkipPopup() => Closed?.Invoke(this, EventArgs.Empty);
}
