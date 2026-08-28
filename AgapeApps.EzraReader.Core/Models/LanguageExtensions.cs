namespace AgapeApps.EzraReader.Core.Models;

using System.Diagnostics.CodeAnalysis;

public static class LanguageExtensions
{
    [RequiresUnreferencedCode("UnreferencedCode")]
    public static string ToName(this LanguageCode code) =>
        new Languages().FindLanguage(code).Name;

    [RequiresUnreferencedCode("UnreferencedCode")]
    public static string ToFullName(this LanguageCode code) =>
        new Languages().FindLanguage(code).FullName;

    [RequiresUnreferencedCode("UnreferencedCode")]
    public static string ToCultureInfoCode(this LanguageCode code) =>
        new Languages().FindLanguage(code).CultureInfoCode;


    [RequiresUnreferencedCode("UnreferencedCode")]
    public static string ToGoogleCode(this LanguageCode code) =>
        new Languages().FindLanguage(code).GoogleCode;

    [RequiresUnreferencedCode("UnreferencedCode")]
    public static string ToWOLAddress(this LanguageCode code) =>
        new Languages().FindLanguage(code).WOLAddress;
}
