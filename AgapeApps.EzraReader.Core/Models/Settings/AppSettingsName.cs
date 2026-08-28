namespace AgapeApps.EzraReader.Core.Models;

using System.Reflection;

public enum AppSettingsName
{
    [Type(AppSettingsType.Numeric)]
    WordsPerMinute,

    [Type(AppSettingsType.Text)]
    LanguageCode,

    [Type(AppSettingsType.Boolean)]
    ReadRightToLeft,

    [Type(AppSettingsType.Numeric)]
    LogLevel,

    [Type(AppSettingsType.Boolean)]
    ThemeIsDark,
}

public sealed class TypeAttribute(AppSettingsType type) : Attribute
{
    public AppSettingsType Type { get; } = type;
}

public static class AppSettingsNameExtensions
{
    public static AppSettingsType SettingsType(this AppSettingsName name)
    {
        FieldInfo fieldInfo = name.GetType().GetField(name.ToString());
        if (fieldInfo != null)
        {
            var attributes =
                (TypeAttribute[])fieldInfo.GetCustomAttributes(
                    typeof(TypeAttribute), false);

            if (attributes.Length > 0)
                return attributes[0].Type;
        }

        // no AppSettingsType attribute found.
        return AppSettingsType.Text;
    }
}

