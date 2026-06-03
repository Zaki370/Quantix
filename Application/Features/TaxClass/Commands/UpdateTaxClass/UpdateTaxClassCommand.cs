using Application.Features.TaxClass.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.TaxClass.Commands.UpdateTaxClass;

public class UpdateTaxClassCommand : IRequest<TaxClassResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
}
