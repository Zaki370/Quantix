using Application.Features.ShippingClass.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ShippingClass.Queries.GetShippingClassById;

public record GetShippingClassByIdQuery(Guid Id, Language Language) : IRequest<ShippingClassResponseDto>;