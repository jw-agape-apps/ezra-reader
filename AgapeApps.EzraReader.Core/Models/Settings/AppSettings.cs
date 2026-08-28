namespace AgapeApps.EzraReader.Core.Models;

public sealed class AppSettings 
    : BaseDomain<AppSettingsID>
{
    public AppSettingsName Name { get; set; }
    public string Value { get; set; } 

    public AppSettingsType Type => Name.SettingsType();

    public int NumericValue
    {
        get
        {
            if (int.TryParse(Value, out int result))
                return result;
            return 0;

        }
    }
    public bool BooleanValue => Value == "1";

    public override string ToString() => $"{Name} {Value}";
}

public sealed class DefaultAppSettings : List<AppSettings>
{
    public DefaultAppSettings()
    {
        AddRange(
        [
            new() { Name = AppSettingsName.WordsPerMinute, Value = "250" },
            new() { Name = AppSettingsName.LanguageCode, Value = "E" },
            new() { Name = AppSettingsName.ReadRightToLeft, Value = "0" },
            new() { Name = AppSettingsName.LogLevel, Value = "0" },
            new() { Name = AppSettingsName.ThemeIsDark, Value = "0" },
        ]);
    }
}

public readonly struct AppSettingsID : IEquatable<AppSettingsID>
{
    public AppSettingsID(Guid value) => Value = value;
    public Guid Value { get; }
    public bool IsEmpty => Value == Guid.Empty;

    public static AppSettingsID New() => new AppSettingsID(Guid.NewGuid());
    public static readonly AppSettingsID Empty = new AppSettingsID(Guid.Empty);

    public static bool operator ==(AppSettingsID a, AppSettingsID b) => a.Equals(b);
    public static bool operator !=(AppSettingsID a, AppSettingsID b) => !(a == b);

    public bool Equals(AppSettingsID other) => Value.Equals(other.Value);
    public bool Equals(Guid other) => Value.Equals(other);
    public override bool Equals(object obj) => obj is AppSettingsID other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();
}
