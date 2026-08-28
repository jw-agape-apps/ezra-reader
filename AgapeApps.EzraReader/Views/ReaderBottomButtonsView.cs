namespace AgapeApps.EzraReader.Views;

internal sealed partial class ReaderBottomButtonsView : BaseContentView
{
    public event EventHandler WordReadButtonClicked;

    public ReaderBottomButtonsView(
        WordsPerMinuteView wordsPerMinuteView,
        IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {View}", nameof(ReaderBottomButtonsView));

        _wordsPerMinuteView = wordsPerMinuteView;

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _wordReadButton.Clicked += OnWordReadButtonClicked;
    }

    private void OnWordReadButtonClicked(object _, EventArgs __)
    {
        Log.Information("Word Read button clicked.");

        WordReadButtonClicked?.Invoke(this, EventArgs.Empty);
    }

    public int WordsPerMinute
    {
        get => _wordsPerMinuteView.WordsPerMinute;
        set => _wordsPerMinuteView.WordsPerMinute = value;
    }
}