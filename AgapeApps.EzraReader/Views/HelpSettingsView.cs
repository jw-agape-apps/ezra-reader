namespace AgapeApps.EzraReader.Views;

internal sealed partial class HelpSettingsView : BaseContentView
{
    public HelpSettingsView(IMediator mediator) : base(mediator)
    {
        Log.Information($"Initialize {GetType().FullName}.");

        InitializeComponent();
        InitializeView();
    }
    private void InitializeView()
    {
    }
}
