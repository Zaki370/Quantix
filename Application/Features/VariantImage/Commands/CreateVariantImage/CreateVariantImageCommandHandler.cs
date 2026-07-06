using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.VariantImage.Commands.CreateVariantImage;
using Application.Features.VariantImage.Dtos;
using AutoMapper;
using Domain.Entities.Catalog;
using Domain.Enums;
using MediatR;

namespace Application.Features.VariantImage.Commands.CreateVariantImage;

public sealed class CreateVariantImageCommandHandler
    : IRequestHandler<CreateVariantImageCommand, VariantImageResponseDto>
{
    private readonly IVariantImageRepositoryCommand _command;
    private readonly IVariantImageRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateVariantImageCommandHandler(
        IVariantImageRepositoryCommand command,
        IVariantImageRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<VariantImageResponseDto> Handle(CreateVariantImageCommand request, CancellationToken cancellationToken)
    {
        // Prüfen, ob die Variante existiert
        var exists = await _query.GetByIdAsync(request.Id, cancellationToken);
        if (exists == null)
            throw new NotFoundException(ErrorCode.VARIANTIMAGE_NOT_FOUND);

        // Mapping → erzeugt ProductVariantImage-Entity
        var entity = _mapper.Map<ProductVariantImage>(request);
        entity.Id = Guid.NewGuid(); // neue Bild-ID

        await _command.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<VariantImageResponseDto>(entity);
    }
}
