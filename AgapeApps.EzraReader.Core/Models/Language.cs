namespace AgapeApps.EzraReader.Core.Models;

using System.Diagnostics.CodeAnalysis;

public sealed class Language
{
    public LanguageCode Code { get; set; } = LanguageCode.E;
    public string EnglishName { get; set; } = "English";
    public string Name { get; set; } = "English";
    public string CultureInfoCode { get; set; } = "en-US";
    public string GoogleCode { get; set; } = "en";
    public string WOLAddress { get; set; } = "https://wol.jw.org/en/wol/dt/r1/lp-e/";
    public bool UseSpaces { get; set; } = true;
    public string FullName => (this.EnglishName == this.Name)
                    ? string.IsNullOrEmpty(Name) ? EnglishName : Name
                    : $"{this.Name} ({this.EnglishName})";

    public override string ToString() => FullName;
}

public sealed class Languages : List<Language>
{
    [RequiresUnreferencedCode("UnreferencedCode")]
    public Languages()
    {
        var content = ResourceStreamer.Read(LanguageCode.E, ResourceItem.Languages);
        if (content != null)
        {
            var serializer = new XmlSerializer(typeof(Language[]), new XmlRootAttribute("ArrayOfLanguage"));
            List<Language> languages = new((Language[])serializer.Deserialize(content));
            this.AddRange(languages.OrderBy(l => l.Code));
        }
    }

    public Language FindLanguage(LanguageCode code)
    {
        var language = this.FirstOrDefault(l => l.Code == code);
        if (language == null)
            return new Language();
        return language;
    }
}

