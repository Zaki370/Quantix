using Application.Features.ShippingClass.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ShippingClass.Commands.CreateShippingClass;

public class CreateShippingClassCommand : IRequest<ShippingClassResponseDto>
{
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? BaseRate { get; set; }
    public bool IsActive { get; set; } = true;
}