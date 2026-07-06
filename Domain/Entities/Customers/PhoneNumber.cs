using Domain.Enums;

namespace Domain.Entities.Customers;

public class PhoneNumber
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Number { get; set; } = string.Empty;
    public PhoneNumberType Type { get; set; } = PhoneNumberType.Mobile;
    public string? Label { get; set; }
    public bool IsPrimary { get; set; }
}
