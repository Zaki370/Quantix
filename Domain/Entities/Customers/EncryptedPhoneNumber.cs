using Domain.Enums;

namespace Domain.Entities.Customers;

public class EncryptedPhoneNumber
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public string CipherText { get; set; } = string.Empty;
    public string IV { get; set; } = string.Empty;

    public PhoneNumberType Type { get; set; } = PhoneNumberType.Mobile;

    public string? Label { get; set; }
}
