using Application.Dtos;
using Application.Features.ProductOption.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductOption.Commands.UpdateProductOption;

public sealed class UpdateProductOptionCommand : IRequest<ProductOptionResponseDto>
{
    public Guid Id { get; set; }

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<UpdateProductOptionValueDto> Values { get; set; } = new();
}