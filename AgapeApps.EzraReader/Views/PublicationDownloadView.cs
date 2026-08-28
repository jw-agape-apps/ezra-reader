namespace AgapeApps.EzraReader.Views;

internal sealed partial class PublicationDownloadView : BaseContentView
{
    public event EventHandler DownloadClicked;

    public PublicationDownloadView(IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {View}", nameof(PublicationDownloadView));

        InitializeComponent();
        InitializeView();
    }

    private void InitializeView()
    {
        var tap = new TapGestureRecognizer();

        tap.Tapped += async (_, _) =>
        {
            await AnimatePress(_downloadButton);

            DownloadClicked?.Invoke(this, EventArgs.Empty);
        };

        _downloadButton.GestureRecognizers.Add(tap);
    }

    private static async Task AnimatePress(View view)
    {
        await view.ScaleTo(0.96, 80, Easing.CubicOut);
        await view.ScaleTo(1, 120, Easing.CubicOut);
    }

    public void SetEpubAvailable(bool available)
    {
        if (available)
        {
            _epubUnavailableLabel.IsVisible = false;
            _downloadButton.IsEnabled = true;
        }

        _downloadButton.IsEnabled = false;
        _progress.IsVisible = false;
        _progress.IsRunning = false;
        _epubUnavailableLabel.Text = "EPUB not available";
        _epubUnavailableLabel.IsVisible = true;
    }

    public void SetFileSize(long bytes)
    {
        var mb = bytes / 1024 / 1024;
        _downloadLabel.Text = $"EPUB ({mb} MB)";
    }

    public void SetProgress(double percent)
    {
        _progress.IsVisible = true;
        _progress.IsRunning = true;

        _downloadLabel.Text = $"Downloading {percent:0}%";
    }

    public void SetDownloading()
    {
        _progress.IsVisible = true;
        _progress.IsRunning = true;

        _downloadLabel.Text = "Downloading...";
    }

    public void SetDownloaded()
    {
        _progress.IsVisible = false;
        _progress.IsRunning = false;

        _downloadLabel.Text = "✔ Downloaded";
    }

    public Publication Publication
    {
        set
        {
            var language = new Languages().FindLanguage(Settings.LanguageCode);

            _imageUrlFallback.Source = value.ImageUrlFallback;
            _titleLabel.Text = value.Title;
            _languageCodeLabel.Text = language?.FullName;
        }
    }
}