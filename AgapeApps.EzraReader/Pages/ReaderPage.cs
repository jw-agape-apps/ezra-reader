namespace AgapeApps.EzraReader.Pages;

internal sealed partial class ReaderPage : BaseContentPage
{
    private readonly PublicationController _publicationController;
    private readonly ReaderController _readerController;
    private readonly ReaderInteropService _interopService;

    public ReaderPage(
        PublicationController publicationController,
        ReaderController readerController,
        ReaderInteropService interopService,
        IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {Page}", nameof(ReaderPage));

        _publicationController = publicationController;
        _readerController = readerController;
        _interopService = interopService;

        InitializeComponent();
        RegisterEvents();
    }

    private void RegisterEvents()
    {
        _publicationController.ProgressChanged += OnProgressChanged;
        _publicationController.ChapterCompleted += OnChapterCompleted;

        _readerController.PauseToggled += (_, _) => UpdateToggleIcon();

        _wpmSlider.ValueChanged += OnWpmChanged;
        _fontSizeSlider.ValueChanged += OnFontSizeChanged;

        _toggleButton.Clicked += OnToggleClicked;
    }

    public override Task LoadData()
    {
        return Task.CompletedTask;
    }

    private void OnWpmChanged(object _, ValueChangedEventArgs e)
    {
        int wpm = (int)e.NewValue;

        _wpmValueLabel.Text = wpm.ToString();

        _readerController.SetWordsPerMinute(wpm);

        _interopService.NotifyRestartTimer();
    }

    private void OnFontSizeChanged(object _, ValueChangedEventArgs e)
    {
        int fontSize = (int)e.NewValue;

        _fontSizeLabel.Text = fontSize.ToString();

        _readerController.SetFontSize(fontSize);
    }

    private async void OnToggleClicked(object _, EventArgs __)
    {
        await _readerController.TogglePauseAsync();

        UpdateToggleIcon();
    }

    private void OnProgressChanged(object _, double progress)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _progressBar.IsVisible = true;
            _progressBar.Progress = progress;
        });
    }

    private void OnChapterCompleted(object _, EventArgs __)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _toggleButton.IconDefinition =
                new SyncFontIcon(SyncFontIcon.IconName.Refresh, 20);
        });
    }

    private void UpdateToggleIcon()
    {
        var icon = _readerController.IsRunning
            ? SyncFontIcon.IconName.Pause
            : SyncFontIcon.IconName.Play;

        _toggleButton.IconDefinition =
            new SyncFontIcon(icon, 20);
    }

    public void StartReader()
    {
        _readerController.SetWordsPerMinute((int)_wpmSlider.Value);
        _readerController.SetFontSize((int)_fontSizeSlider.Value);

        _progressBar.Progress = 0;
        _progressBar.IsVisible = true;

        UpdateToggleIcon();
    }
}