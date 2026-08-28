namespace AgapeApps.EzraReader.Publications.Entities;

[Table("Book")]
internal sealed class BookEntity : BaseEntity
{
    public Guid PublicationID { get; init; }
    public int Number { get; set; }
    public string Title { get; set; }
}