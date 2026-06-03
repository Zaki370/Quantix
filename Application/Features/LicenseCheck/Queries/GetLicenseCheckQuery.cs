using Application.Common.Interfaces;
using Application.Features.LicenseCheck.Dtos;
using MediatR;

namespace Application.Features.LicenseCheck.Queries;

public sealed record GetLicenseCheckQuery : IRequest<LicenseCheckResponseDto>;
