namespace AgapeApps.EzraReader.Core.Helpers;

internal static class DatabaseHelper
{
    public static string BasePath
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Settings.LocalFolder))
            {
                if (!Directory.Exists(Settings.LocalFolder))
                    Directory.CreateDirectory(Settings.LocalFolder);
            }
            return Settings.LocalFolder;
        }
    }

    public static SQLiteConnection Connection
    {
        get
        {
            var database = $"EzraReader.db3";
            var databasePath = Path.Combine(BasePath, database);

            Log.Information($"Database: {databasePath}");

            return new SQLiteConnection(databasePath, Constants.Flags);
        }
    }
}
