namespace AgapeApps.EzraReader.Publications.Entities;

[Table("Watchtower")]
internal sealed class WatchtowerStudyEditionEntity : BaseEntity
{
    public int Year { get; init; }
    public int WeekNumber { get; init; }
    public DateTime DateTime => GetDateTime(Year, WeekNumber);

    [MaxLength(2)]
    public string LanguageCode { get; init; }
    public int TextDirectionID { get; init; }

    public string ArticleNumber { get; set; }
    public string ArticleTheme { get; set; }
    public string Link { get; set; }

    public int Song2 { get; set; }
    public string Song2Text { get; set; }
    public int Song3 { get; set; }
    public string Song3Text { get; set; }

    private DateTime _calculatedDate;

    [Column("CalculatedDate"), Indexed, NotNull]
    public DateTime CalculatedDate
    {
        get => _calculatedDate = GetDateTime(Year, WeekNumber);
        set => _calculatedDate = value;
    }
}
