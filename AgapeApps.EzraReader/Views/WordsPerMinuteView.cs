namespace AgapeApps.EzraReader.Views;

internal sealed partial class WordsPerMinuteView : BaseContentView
{
    public event EventHandler<int> WordsPerMinuteChanged;

    private readonly WordsPerMinuteService _wordsPerMinuteService;

    public WordsPerMinuteView(
        WordsPerMinuteService wordsPerMinuteService,
        IMediator mediator) : base(mediator)
    {
        Log.Information("Initialize {View}", nameof(WordsPerMinuteView));

        _wordsPerMinuteService = wordsPerMinuteService;

        InitializeComponent();
        RegisterEvents();
        InitializeState();
    }

    private void InitializeState()
    {
        SetWordsPerMinute(Settings.WordsPerMinute);
    }

    private void RegisterEvents()
    {
        var decreaseTap = new TapGestureRecognizer();
        decreaseTap.Tapped += OnDecreaseTapped;
        _decreaseWPM.GestureRecognizers.Add(decreaseTap);

        var increaseTap = new TapGestureRecognizer();
        increaseTap.Tapped += OnIncreaseTapped;
        _increaseWPM.GestureRecognizers.Add(increaseTap);
    }

    private void OnDecreaseTapped(object _, TappedEventArgs e)
    {
        Log.Information("Decrease WPM clicked.");

        _wordsPerMinuteService.Decrease();

        var value = Settings.WordsPerMinute;
        SetWordsPerMinute(value);

        WordsPerMinuteChanged?.Invoke(this, value);
    }

    private void OnIncreaseTapped(object _, TappedEventArgs e)
    {
        Log.Information("Increase WPM clicked.");

        _wordsPerMinuteService.Increase();

        var value = Settings.WordsPerMinute;
        SetWordsPerMinute(value);

        WordsPerMinuteChanged?.Invoke(this, value);
    }

    private void SetWordsPerMinute(int value)
    {
        _wordsPerMinuteLabel.Text = value.ToString();
    }

    public int WordsPerMinute
    {
        get => int.TryParse(_wordsPerMinuteLabel.Text, out var value) ? value : 0;
        set => SetWordsPerMinute(value);
    }
}