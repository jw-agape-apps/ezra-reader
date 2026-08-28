namespace AgapeApps.EzraReader.Publications.Mappers;

internal static class PublicationMapper
{
    public static PublicationEntity ToEntity(this Publication publication) =>
        publication == null ? null : new()
        {
            ID = publication.ID.Value,
            PublicationTypeID = (int)publication.PublicationType,
            LanguageCode = publication.LanguageCode.ToString(),
            Title = publication.Title,
            IssueYear = publication.Issue == null
                ? null
                : publication.Issue.year,
            IssueMonth = publication.Issue == null
                ? null
                : publication.Issue.month,
        };

    public static Publication ToDomain(this PublicationEntity entity) =>
        entity == null ? null : new()
        {
            ID = new(entity.ID),
            PublicationType = (PublicationType)entity.PublicationTypeID,
            LanguageCode = Enum.Parse<LanguageCode>(entity.LanguageCode),
            Title = entity.Title,
            Issue = !entity.IssueYear.HasValue || !entity.IssueMonth.HasValue
                ? null
                : new YearMonth(entity.IssueYear.Value, entity.IssueMonth.Value),
        };
}