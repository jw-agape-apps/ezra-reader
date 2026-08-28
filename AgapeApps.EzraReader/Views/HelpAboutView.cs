namespace AgapeApps.EzraReader.Views;

internal sealed partial class HelpAboutView : BaseContentView
{
    public HelpAboutView(IMediator mediator) : base(mediator)
    {
        Log.Information($"Initialize {GetType().FullName}.");

        InitializeComponent();
        InitializeView();
    }
    private void InitializeView()
    {
    }
}
