using Application.Common.Interfaces;
using AutoMapper;
using Domain.Enums;
using Domain.Interfaces;
using System.Text.Json;

namespace Infrastructure.Services;

public class TranslationService : ITranslationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _translations;
    private readonly IMapper _mapper;

    public TranslationService(IMapper mapper)
    {
        _mapper = mapper;
        _translations = new Dictionary<string, Dictionary<string, string>>();
        LoadTranslations();
    }

    private void LoadTranslations()
    {
        var languages = new[] { "de", "en", "fr" };

        foreach (var lang in languages)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "Emails", $"{lang}.json");
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                var dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);

                var flatDict = new Dictionary<string, string>();
                FlattenDictionary(dict, flatDict);
                _translations[lang] = flatDict;
            }
        }
    }

    private void FlattenDictionary(Dictionary<string, JsonElement> source, Dictionary<string, string> target, string prefix = "")
    {
        foreach (var kvp in source)
        {
            var key = string.IsNullOrEmpty(prefix) ? kvp.Key : $"{prefix}.{kvp.Key}";

            if (kvp.Value.ValueKind == JsonValueKind.Object)
            {
                var nested = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(kvp.Value.GetRawText());
                FlattenDictionary(nested, target, key);
            }
            else
            {
                target[key] = kvp.Value.GetString() ?? "";
            }
        }
    }

    public string Get(string key, string language = "de")
    {
        if (_translations.TryGetValue(language, out var langDict) && langDict.TryGetValue(key, out var value))
            return value;

        // Fallback to English
        if (_translations.TryGetValue("en", out var enDict) && enDict.TryGetValue(key, out var enValue))
            return enValue;

        return key;
    }

    public string GetEmailTemplate(string template, string language, params (string key, string value)[] replacements)
    {
        var text = Get($"{template}.message", language);
        var subject = Get($"{template}.subject", language);
        var greeting = Get($"{template}.greeting", language);
        var valid = Get($"{template}.valid", language);
        var signature = Get($"{template}.signature", language);

        var body = $@"
            <h2>{greeting}</h2>
            <p>{text}</p>
            <p>{string.Join("<br/>", replacements.Select(r => $"{r.key}: <strong>{r.value}</strong>"))}</p>
            <p><small>{valid}</small></p>
            <hr/>
            <p>{signature}</p>
        ";

        return body;
    }

    public TTranslation GetOrCreate<TTranslation>(
        ICollection<TTranslation> translations,
        Language language)
        where TTranslation : ITranslatable, new()
    {
        var existing = translations.FirstOrDefault(x => x.Language == language);

        if (existing != null)
            return existing;

        var created = new TTranslation
        {
            Language = language
        };

        translations.Add(created);

        return created;
    }
}