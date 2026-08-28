namespace AgapeApps.EzraReader.Core.Database;

public sealed class DatabaseFactory : IDatabaseFactory
{
    private readonly object _lock = new();

    public SQLiteConnection Create(LanguageCode? languageCode = null)
    {
        var fileName = $"EzraReader.db3";
        if (languageCode.HasValue)
            fileName = $"EzraReader-{languageCode}.db3";

        var fullPath = Path.Combine(
            Settings.LocalFolder, 
            fileName);

        return new SQLiteConnection(fullPath, Constants.Flags);
    }

    public SQLiteConnection Connection => Create(null);

    public void Cleanup()
    {
        var files = Directory.GetFiles(
            Settings.LocalFolder, 
            "*.db3");

        foreach (var file in files)
        {
            try
            {
                File.Delete(file);
            }
            catch
            {
                // eventueel ILogger injecteren later
            }
        }
    }
}