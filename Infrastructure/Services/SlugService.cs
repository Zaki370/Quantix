using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Infrastructure.Services;

public class SlugService : ISlugService
{
    private readonly IProductRepositoryQuery _productQuery;

    public SlugService(IProductRepositoryQuery productQuery)
    {
        _productQuery = productQuery;
    }

    public async Task<string> GenerateUniqueSlugAsync(
        string baseText,
        Guid storeId,
        CancellationToken cancellationToken = default)
    {
        var slug = ToSeoSlug(baseText);

        // Fallback falls alles weggefiltert wurde
        if (string.IsNullOrWhiteSpace(slug))
            slug = "product";

        var uniqueSlug = slug;
        var counter = 1;

        while (await _productQuery.SlugExistsAsync(uniqueSlug, storeId, cancellationToken))
        {
            uniqueSlug = $"{slug}-{counter}";
            counter++;
        }

        return uniqueSlug;
    }

    private static string ToSeoSlug(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "product";

        text = text.Trim().ToLowerInvariant();

        // 1) Umlaute & ß ersetzen
        text = text
            .Replace("ä", "ae")
            .Replace("ö", "oe")
            .Replace("ü", "ue")
            .Replace("ß", "ss");

        // 2) Unicode Normalisierung (Akzente entfernen)
        text = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (var c in text)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        text = sb.ToString().Normalize(NormalizationForm.FormC);

        // 3) Sonderzeichen entfernen
        text = Regex.Replace(text, @"[^a-z0-9\s-]", "");

        // 4) Leerzeichen → Bindestriche
        text = Regex.Replace(text, @"\s+", "-");

        // 5) Mehrere Bindestriche reduzieren
        text = Regex.Replace(text, @"-+", "-");

        text = text.Trim('-');

        // 6) Optional: Länge begrenzen (z. B. 120 Zeichen)
        if (text.Length > 120)
            text = text[..120];

        return string.IsNullOrWhiteSpace(text) ? "product" : text;
    }
}
