using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Infrastructure.Services;

public class SkuService : ISkuService
{
    private readonly IProductVariantRepositoryQuery _variantQuery;

    public SkuService(IProductVariantRepositoryQuery variantQuery)
    {
        _variantQuery = variantQuery;
    }

    public async Task<string> GenerateUniqueSkuAsync(
        string productName,
        string? option1,
        string? option2,
        CancellationToken cancellationToken = default)
    {
        var baseSku = BuildBaseSku(productName, option1, option2);

        // Fallback falls alles weggefiltert wurde
        if (string.IsNullOrWhiteSpace(baseSku))
            baseSku = "SKU";

        var uniqueSku = baseSku;
        var counter = 1;

        while (await _variantQuery.SkuExistsAsync(uniqueSku, cancellationToken))
        {
            uniqueSku = $"{baseSku}-{counter}";
            counter++;
        }

        return uniqueSku;
    }

    private static string BuildBaseSku(string productName, string? option1, string? option2)
    {
        // Null/Empty Optionen ignorieren
        var parts = new[] { productName, option1, option2 }
            .Where(x => !string.IsNullOrWhiteSpace(x));

        var raw = string.Join(" ", parts).ToLowerInvariant();

        // Unicode Normalisierung (Akzente entfernen)
        raw = raw.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (var c in raw)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        raw = sb.ToString().Normalize(NormalizationForm.FormC);

        // Sonderzeichen entfernen
        raw = Regex.Replace(raw, @"[^a-z0-9\s-]", "");

        // Leerzeichen → Bindestriche
        raw = Regex.Replace(raw, @"\s+", "-");

        // Mehrere Bindestriche reduzieren
        raw = Regex.Replace(raw, @"-+", "-");

        raw = raw.Trim('-');

        // Optional: SKU-Länge begrenzen (z. B. 40 Zeichen)
        if (raw.Length > 40)
            raw = raw[..40];

        return raw.ToUpperInvariant();
    }
}
