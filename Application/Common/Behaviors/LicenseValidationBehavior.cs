using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Enums;
using MediatR;

namespace Application.Common.Behaviors;

public class LicenseValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    private readonly ILicenseService _licenseService;

    public LicenseValidationBehavior(ILicenseService licenseService)
    {
        _licenseService = licenseService;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!await _licenseService.IsLicenseValidAsync())
            throw new UnauthorizedException(ErrorCode.UNAUTHORIZED, "License is not valid.");

        return await next();
    }
}
