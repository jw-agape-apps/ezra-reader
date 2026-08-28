namespace AgapeApps.EzraReader.Publications.Entities;

[Table("Chapter")]
internal sealed class ChapterEntity : BaseEntity
{
    public Guid PublicationID { get; init; }
    public Guid? BookID { get; init; }
    public int Number { get; set; }
    public string Title { get; set; }
    public string DocumentName { get; set; }
    public string StudyQuestions { get; set; }
}
