namespace AgapeApps.EzraReader.Publications.Mappers;

internal static class TranslationMapper
{
    public static TranslationEntity ToEntity(this Translation translation) =>
        translation == null ? null : new()
        {
            ID = translation.ID.Value,
            PublicationID = translation.PublicationID.Value,
            Key = translation.Key,
            Value = translation.Value
        };

    public static Translation ToDomain(this TranslationEntity entity) =>
        entity == null ? null : new()
        {
            ID = new(entity.ID),
            PublicationID = new(entity.PublicationID),
            Key = entity.Key,
            Value = entity.Value
        };
}