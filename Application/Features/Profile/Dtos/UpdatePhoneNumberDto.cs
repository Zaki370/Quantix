using Domain.Enums;

namespace Application.Features.Profile.Dtos;

public class UpdatePhoneNumberDto
{
    public Guid? Id { get; set; } // null = new
    public string Number { get; set; } = string.Empty;
    public PhoneNumberType Type { get; set; }
    public string? Label { get; set; }
    public bool IsPrimary { get; set; }
}
