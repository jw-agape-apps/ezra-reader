namespace AgapeApps.EzraReader.Pages;

internal sealed partial class HelpPage : BaseContentPage
{
    public HelpPage(
        HelpMainView helpMainView,
        HelpSettingsView helpSettingsView,
        HelpAboutView helpAboutView,
        IMediator mediator) : base(mediator)
    {
        Log.Information($"Initialize {GetType().FullName}.");

        _helpMainView = helpMainView;
        _helpSettingsView = helpSettingsView;
        _helpAboutView = helpAboutView;

        InitializeComponent();
        InitializeView();
    }

    private void InitializeView()
    {
    }

    public override async Task LoadData()
    {

    }
}
