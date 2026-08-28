namespace AgapeApps.EzraReader.Publications.Mappers;

internal static class ChapterMapper
{
    public static ChapterEntity ToEntity(this Chapter chapter) =>
        chapter == null ? null : new()
        {
            ID = chapter.ID.Value,
            PublicationID = chapter.PublicationID.Value,
            BookID = chapter.BookID == null ? null : chapter.BookID.Value.Value,
            Number = chapter.Number,
            Title = chapter.Title,
            DocumentName = chapter.DocumentName,
            StudyQuestions = string.Join("\n", chapter.StudyQuestions ?? []),
        };

    public static Chapter ToDomain(this ChapterEntity entity) =>
        entity == null ? null : new()
        {
            ID = new(entity.ID),
            PublicationID = new (entity.PublicationID),
            BookID = entity.BookID.HasValue ? new(entity.BookID.Value) : null,
            Number = entity.Number,
            Title = entity.Title,
            DocumentName = entity.DocumentName,
            StudyQuestions = entity.StudyQuestions?.Split('\n').ToList() ?? [],
        };
}

 