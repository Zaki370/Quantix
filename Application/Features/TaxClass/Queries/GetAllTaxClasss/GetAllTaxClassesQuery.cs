using Application.Features.TaxClass.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.TaxClass.Queries.GetAllTaxClasss;

public class GetAllTaxClassesQuery : IRequest<IEnumerable<TaxClassResponseDto>> 
{
    public Language Language { get; set; }
}