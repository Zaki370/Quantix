namespace Application.Features.LicenseCheck.Dtos;

public sealed class LicenseCheckResponseDto
{
    public bool Ok { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}

