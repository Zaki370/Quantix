using Application.Features.TaxClass.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.TaxClass.Commands.CreateTaxClass;

public class CreateTaxClassCommand : IRequest<TaxClassResponseDto>
{
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}
