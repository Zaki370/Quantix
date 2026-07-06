namespace Domain.Entities.Customers;

public class EncryptedBankAccount
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    // 🔐 Sensible Daten (verschlüsselt)
    public string IbanEncrypted { get; set; } = string.Empty;
    public string BicEncrypted { get; set; } = string.Empty;
    public string AccountHolderEncrypted { get; set; } = string.Empty;
    public string BankNameEncrypted { get; set; } = string.Empty;

    // IVs
    public string IbanIV { get; set; } = string.Empty;
    public string BicIV { get; set; } = string.Empty;
    public string AccountHolderIV { get; set; } = string.Empty;
    public string BankNameIV { get; set; } = string.Empty;

    // 🔓 Nicht-sensitiv
    public string? DisplayName { get; set; } // "Privatkonto", "Geschäftskonto"
    public bool IsDefault { get; set; }
}
