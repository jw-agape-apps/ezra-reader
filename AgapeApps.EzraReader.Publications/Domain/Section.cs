namespace AgapeApps.EzraReader.Publications.Domain;

public sealed class Section
{
    [JsonPropertyName("st")]
    public string SubTitle { get; set; }

    [JsonPropertyName("al")]
    public List<Alinea> Alineas { get; set; } = [];

    public override string ToString()
    {
        var alineaNumbers = Alineas.Select(a => a.Number).ToList();
        return $"{SubTitle} ({string.Join(", ", alineaNumbers)})";
    }
}

public class Sections : List<Section>
{
    public Sections(IEnumerable<Section> sections) : base(sections)
    { }
}
