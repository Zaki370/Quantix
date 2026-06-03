using Application.Features.ShippingClass.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ShippingClass.Queries.GetAllShippingClasss;

public record GetAllShippingClassesQuery(Language Language) : IRequest<IEnumerable<ShippingClassResponseDto>>;
