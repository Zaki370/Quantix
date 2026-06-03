using Domain.Enums;

namespace Application.Features.PhoneNumber.Dtos;

public class PhoneNumberDto
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public PhoneNumberType Type { get; set; }
    public string? Label { get; set; }
    public bool IsPrimary { get; set; }
}