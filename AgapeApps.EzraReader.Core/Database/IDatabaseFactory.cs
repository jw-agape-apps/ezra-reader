namespace AgapeApps.EzraReader.Core.Database;

public interface IDatabaseFactory
{
    SQLiteConnection Connection { get; }
    SQLiteConnection Create(LanguageCode? languageCode);
    void Cleanup();
}