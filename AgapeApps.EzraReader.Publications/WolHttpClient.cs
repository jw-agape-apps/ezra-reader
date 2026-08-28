namespace AgapeApps.EzraReader.Publications;

using System.Text.Json;

public sealed class WolHttpClient
{
    private readonly HttpClient _client;

    public WolHttpClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<T> GetAsync<T>(string uri)
    {
        HttpResponseMessage response = await _client.GetAsync(uri);
        string jsonResponse = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<T>(jsonResponse);   
    }
}
