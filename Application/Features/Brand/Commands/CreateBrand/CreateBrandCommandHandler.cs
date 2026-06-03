using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Brand.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.CreateBrand;

public class CreateBrandCommandHandler
    : IRequestHandler<CreateBrandCommand, BrandResponseDto>
{
    private readonly IBrandRepositoryCommand _repo;
    private readonly IBrandRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateBrandCommandHandler(
        IBrandRepositoryCommand repo,
        IBrandRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<BrandResponseDto> Handle(
    CreateBrandCommand request,
    CancellationToken cancellationToken)
    {
        if (await _query.ExistsByNameAsync(request.Name, cancellationToken))
            throw new ConflictException(
                ErrorCode.BRAND_NAME_ALREADY_EXISTS,
                $"Brand mit Namen '{request.Name}' existiert bereits.");

        // Brand + Translation direkt aus Command mappen
        var brand = _mapper.Map<Domain.Entities.Brand>(request);

        await _repo.AddAsync(brand, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BrandResponseDto>(brand, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
