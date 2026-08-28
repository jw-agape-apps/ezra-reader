namespace AgapeApps.EzraReader.Controllers;

internal sealed class PublicationController
{
    public event EventHandler<double> ProgressChanged;
    public event EventHandler ChapterCompleted;

    private readonly IMediator _mediator;

    private Publication _publication;
    private int _chapterNumber;

    public Chapter CurrentChapter { get; private set; }

    public string[] Words { get; private set; } = [];

    public string CurrentWord { get; private set; } = "";

    public int CurrentIndex { get; private set; }

    public string PreviousWord =>
        Words.Length == 0
            ? ""
            : Words[Math.Max(CurrentIndex - 1, 0)];

    public PublicationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<Publication> RequestPublication(
        Publication publication,
        int chapterNumber)
    {
        _publication = await _mediator.Send(
            new PublicationSingleQuery(publication.ID));

        if (_publication == null)
            return null;

        _chapterNumber = chapterNumber;

        LoadChapter(_chapterNumber);

        return _publication;
    }

    private void LoadChapter(int chapterNumber)
    {
        CurrentChapter =
            _publication.Chapters
                .FirstOrDefault(c => c.Number == chapterNumber);

        Words = BuildWords(CurrentChapter);

        ResetWord();
    }

    public void PreviousChapter()
    {
        if (_chapterNumber <= 1)
            return;

        _chapterNumber--;

        LoadChapter(_chapterNumber);
    }

    public void NextChapter()
    {
        if (_publication == null)
            return;

        int last = _publication.Chapters[^1].Number;

        if (_chapterNumber >= last)
            return;

        _chapterNumber++;

        LoadChapter(_chapterNumber);
    }

    public void ResetWord()
    {
        CurrentIndex = 0;

        if (Words.Length > 0)
            CurrentWord = Words[0];

        NotifyProgress();
    }

    public void SetNextWord()
    {
        CurrentIndex++;

        if (CurrentIndex >= Words.Length)
        {
            CurrentWord = "";
            ChapterCompleted?.Invoke(this, EventArgs.Empty);
            return;
        }

        CurrentWord = Words[CurrentIndex];

        NotifyProgress();
    }

    private void NotifyProgress()
    {
        if (Words.Length == 0)
            return;

        double progress =
            (double)CurrentIndex / (Words.Length - 1) * 100;

        ProgressChanged?.Invoke(this, progress);
    }

    private static string[] BuildWords(Chapter chapter)
    {
        if (chapter == null)
            return [];

        return chapter.Sections
            .SelectMany(s => s.Alineas)
            .Select(a => a.Text)
            .Aggregate((a, b) => $"{a} {b}")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}