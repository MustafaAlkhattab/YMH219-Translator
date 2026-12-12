using System.Text.Json;

namespace YMH219Translator;

public sealed class TranslationHistoryStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public string FilePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219-Translator",
        "history.json");

    public async Task<List<TranslationEntry>> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(FilePath))
        {
            return [];
        }

        try
        {
            await using var stream = File.OpenRead(FilePath);
            return await JsonSerializer.DeserializeAsync<List<TranslationEntry>>(stream, JsonOptions, cancellationToken) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
        catch (IOException)
        {
            return [];
        }
    }

    public async Task SaveAsync(IReadOnlyCollection<TranslationEntry> entries, CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(FilePath)!;
        Directory.CreateDirectory(directory);
        await using var stream = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(stream, entries, JsonOptions, cancellationToken);
    }
}

public sealed record TranslationEntry(
    string SourceText,
    string TranslatedText,
    string SourceLanguageCode,
    string SourceLanguageName,
    string TargetLanguageCode,
    string TargetLanguageName,
    DateTime CreatedAt)
{
    public override string ToString()
    {
        var preview = SourceText.ReplaceLineEndings(" ");
        if (preview.Length > 54)
        {
            preview = preview[..51] + "...";
        }

        return $"{CreatedAt:dd.MM HH:mm}  {SourceLanguageCode.ToUpperInvariant()} → {TargetLanguageCode.ToUpperInvariant()}  {preview}";
    }
}
