using Domain.Entities.Identity;

namespace Domain.Entities.Customers;

public class Customer : User
{
    // Verschlüsselte Namen
    public string FirstNameEncrypted { get; set; } = string.Empty;
    public string LastNameEncrypted { get; set; } = string.Empty;

    // Suchbare Versionen (nicht sensitiv)
    public string FirstNameSearch { get; set; } = string.Empty;
    public string LastNameSearch { get; set; } = string.Empty;

    // Verschlüsselte Adressen
    public ICollection<EncryptedAddress> EncryptedAddresses { get; set; } = new List<EncryptedAddress>();

    // Verschlüsselte Telefonnummern
    public ICollection<EncryptedPhoneNumber> EncryptedPhoneNumbers { get; set; } = new List<EncryptedPhoneNumber>();

    // Bankkonten
    public ICollection<EncryptedBankAccount> EncryptedBankAccounts { get; set; } = new List<EncryptedBankAccount>();
}
