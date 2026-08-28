namespace AgapeApps.EzraReader.Publications.Domain;

public sealed class Alinea
{
    [JsonPropertyName("nu")]
    public int Number {  get; set; }

    [JsonPropertyName("qn")]
    public string Question { get; set; }

    [JsonPropertyName("tx")]
    public string Text { get; set; }

    public override string ToString() => Number.ToString();
}
