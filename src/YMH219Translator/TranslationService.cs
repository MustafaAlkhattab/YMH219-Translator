using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace YMH219Translator;

public sealed class TranslationService
{
    private static readonly HttpClient Client = CreateClient();
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private const string Endpoint = "https://api.mymemory.translated.net/get";

    public async Task<string> TranslateAsync(
        string text,
        string sourceLanguage,
        string targetLanguage,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceLanguage);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetLanguage);

        var pair = Uri.EscapeDataString($"{sourceLanguage}|{targetLanguage}");
        var url = $"{Endpoint}?q={Uri.EscapeDataString(text)}&langpair={pair}";
        using var response = await Client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            if ((int)response.StatusCode == 429)
            {
                throw new TranslationException("API isteği sınırına ulaşıldı. Bir süre sonra yeniden deneyin.");
            }

            throw new TranslationException($"Çeviri servisi HTTP {(int)response.StatusCode} yanıtı verdi.");
        }

        var payload = await response.Content.ReadFromJsonAsync<MyMemoryResponse>(JsonOptions, cancellationToken);
        if (payload?.ResponseStatus != 200)
        {
            var details = string.IsNullOrWhiteSpace(payload?.ResponseDetails)
                ? "Servis çeviri üretemedi."
                : payload.ResponseDetails;
            throw new TranslationException(details);
        }

        var translated = WebUtility.HtmlDecode(payload.ResponseData?.TranslatedText ?? string.Empty).Trim();
        if (translated.Length == 0)
        {
            throw new TranslationException("Çeviri servisi boş bir sonuç döndürdü.");
        }

        return translated;
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        return client;
    }

    private sealed class MyMemoryResponse
    {
        [JsonPropertyName("responseStatus")]
        public int ResponseStatus { get; init; }

        [JsonPropertyName("responseDetails")]
        public string? ResponseDetails { get; init; }

        [JsonPropertyName("responseData")]
        public MyMemoryData? ResponseData { get; init; }
    }

    private sealed class MyMemoryData
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; init; }
    }
}

public sealed class TranslationException(string message) : Exception(message)
{
}
