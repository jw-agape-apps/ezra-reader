namespace AgapeApps.EzraReader.Views;

internal sealed partial class HelpMainView : BaseContentView
{
    public HelpMainView(IMediator mediator) : base(mediator)
    {
        Log.Information($"Initialize {GetType().FullName}.");

        InitializeComponent();
        InitializeView();
    }
    private void InitializeView()
    {
    }
}
