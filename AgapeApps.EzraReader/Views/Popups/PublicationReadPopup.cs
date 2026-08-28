namespace AgapeApps.EzraReader.Views.Popups;

internal sealed partial class PublicationReadPopup : BasePopupView
{
    private readonly ReadProcessor _readProcessor;

    public PublicationReadPopup(ReadProcessor readProcessor)
    {
        Log.Information($"Initialize {GetType().FullName}.");

        _readProcessor = readProcessor;

        InitializeComponent();
        InitializeView();
    }

    private void InitializeView()
    {
        _readProcessor.ReadCompleted += async (s, e) =>
        {
            Log.Information("Read completed successfully.");
            HidePopup();
        };
    }   

    public async Task<Publication> ReadPublication(Publication requestPublication)
    {
        return await _readProcessor.ProcessReadAsync(requestPublication);
    }
}
