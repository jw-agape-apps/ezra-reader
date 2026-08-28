namespace AgapeApps.EzraReader.Core.Mappers;

internal static class ImportMapper
{
    public static ImportEntity ToEntity(this Import import) =>
        import == null ? null : new()
        {
            ID = import.ID.Value,
            Publication = import.Publication,
            LanguageCode = import.LanguageCode.ToString(),
            DateTime = import.DateTime,
            ProcessingTime = import.ProcessingTime,
            Message = import.Message
        };

    public static Import ToDomain(this ImportEntity entity) =>
        entity == null ? null : new()
        {
            Publication = entity.Publication,
            LanguageCode = Enum.Parse<LanguageCode>(entity.LanguageCode),
            ProcessingTime = entity.ProcessingTime,
            Message = entity.Message,
        };
}
