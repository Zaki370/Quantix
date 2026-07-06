namespace Domain.Entities.Catalog;

public class ProductSeo
{
    // Primärschlüssel der SEO-Entität
    // Nur technische DB-Identität, nicht fachlich relevant
    public Guid Id { get; set; }

    // Verbindung zum Product (1:1 Beziehung)
    // Beispiel: ProductId = "a1b2"
    public Guid ProductId { get; set; }

    // Navigation zum Product
    public Product Product { get; set; } = default!;

    // SEO Titel (wird im <title>-Tag im Browser verwendet)
    // Beispiel:
    // "Nike Air Max 90 kaufen | Offizielle Sneakers"
    public string MetaTitle { get; set; } = default!;

    // SEO Beschreibung (wird in Google-Suchergebnissen angezeigt)
    // Beispiel:
    // "Nike Air Max 90 - klassische Sneaker mit Komfort und Style. Jetzt bestellen."
    public string MetaDescription { get; set; } = default!;
}