namespace Domain.Entities;

public class TaxClassTranslation
{
    public Guid Id { get; set; }

    public Guid TaxClassId { get; set; }
    public TaxClass TaxClass { get; set; } = null!;

    public string Language { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
