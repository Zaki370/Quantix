using Application.Features.TaxClass.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.TaxClass.Queries.GetTaxClassById;

public class GetTaxClassByIdQuery : IRequest<TaxClassResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; }
}