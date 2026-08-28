namespace AgapeApps.EzraReader.Publications.Mappers;

internal static class BookMapper
{
    public static BookEntity ToEntity(this Book book) =>
        book == null ? null : new()
        {
            ID = book.ID.Value,
            PublicationID = book.PublicationID.Value,
            Number = book.Number,
            Title = book.Title,
        };

    public static Book ToDomain(this BookEntity entity) =>
        entity == null ? null : new()
        {
            ID = new(entity.ID),
            PublicationID = new(entity.PublicationID),
            Number = entity.Number,
            Title = entity.Title,
        };
}