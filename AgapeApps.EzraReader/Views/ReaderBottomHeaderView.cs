namespace AgapeApps.EzraReader.Views;

internal sealed partial class ReaderBottomHeaderView : BaseContentView
{
    public event EventHandler CloseButtonClicked;

    public ReaderBottomHeaderView(IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {View}", nameof(ReaderBottomHeaderView));

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _closeIconBorder.Clicked += OnCloseIconClicked;
    }

    private void OnCloseIconClicked(object _, EventArgs __)
    {
        Log.Information("Close icon clicked.");

        CloseButtonClicked?.Invoke(this, EventArgs.Empty);
    }

    public string Title
    {
        get => _titleLabel.Text ?? string.Empty;
        set => _titleLabel.Text = value;
    }

    public string SubTitle
    {
        get => _subTitleLabel.Text ?? string.Empty;
        set => _subTitleLabel.Text = value;
    }
}