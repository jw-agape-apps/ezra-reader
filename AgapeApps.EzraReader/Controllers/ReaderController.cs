namespace AgapeApps.EzraReader.Controllers;

internal sealed class ReaderController
{
    public event EventHandler PauseToggled;

    // ===== Appearance =====

    public string SelectedSchemeKey { get; set; } = "white-on-black";

    public ColorScheme CurrentScheme { get; set; } =
        ColorSchemeSettings.ColorSchemes["white-on-black"];

    public string SelectedFont { get; set; } = "Georgia";

    public int FontSize { get; set; } = 48;

    // ===== Speed =====

    public int WordsPerMinute { get; set; } = 550;

    // ===== Reader state =====

    public bool ReaderStarted { get; set; }

    public bool IsRunning { get; set; }

    public bool IsComplete { get; set; }

    public bool IsCountdownActive { get; set; }

    public string CountdownText { get; set; } = "";

    private const double LongPauseFactor = 2.5;
    private const double ShortPauseFactor = 1.5;

    public ReaderController(PublicationController publicationController)
    {
        publicationController.ChapterCompleted += (_, _) =>
        {
            IsComplete = true;
            IsRunning = false;
        };
    }

    public async Task TogglePauseAsync()
    {
        if (!ReaderStarted)
        {
            ReaderStarted = true;
            IsRunning = true;

            PauseToggled?.Invoke(this, EventArgs.Empty);
            return;
        }

        IsRunning = !IsRunning;

        PauseToggled?.Invoke(this, EventArgs.Empty);

        await Task.CompletedTask;
    }

    public TimeSpan GetInterval()
        => TimeSpan.FromMilliseconds(60000.0 / WordsPerMinute);

    public TimeSpan GetMicropauseAdjustedInterval(char lastChar)
    {
        double factor = lastChar switch
        {
            '.' or '?' or '!' => LongPauseFactor,
            ',' or ';' or ':' => ShortPauseFactor,
            _ => 1.0
        };

        return TimeSpan.FromMilliseconds(
            GetInterval().TotalMilliseconds * factor);
    }

    public void SetWordsPerMinute(int value)
    {
        if (value <= 0)
            return;

        WordsPerMinute = value;
    }

    public void SetFontSize(int size)
    {
        if (size <= 0)
            return;

        FontSize = size;
    }

    public void Reset()
    {
        ReaderStarted = false;
        IsRunning = false;
        IsComplete = false;
        IsCountdownActive = false;
        CountdownText = "";
    }
}