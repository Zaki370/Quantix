using Application.Features.ProductOption.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductOption.Commands.CreateProductOption;

public sealed class CreateProductOptionCommand : IRequest<ProductOptionResponseDto>
{
    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<CreateProductOptionValueDto> Values { get; set; } = new();
}