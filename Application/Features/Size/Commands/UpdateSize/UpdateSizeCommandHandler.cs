using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Size.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using Domain.Enums;
using MediatR;

namespace Application.Features.Size.Commands.UpdateSize;

public class UpdateSizeCommandHandler
    : IRequestHandler<UpdateSizeCommand, SizeResponseDto>
{
    private readonly ISizeRepositoryCommand _repo;
    private readonly ISizeRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateSizeCommandHandler(
        ISizeRepositoryCommand repo,
        ISizeRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<SizeResponseDto> Handle(
        UpdateSizeCommand request,
        CancellationToken cancellationToken)
    {
        // LOAD
        var size = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.SIZE_NOT_FOUND);

        // BASE UPDATE (AutoMapper)
        _mapper.Map(request, size);
        size.UpdatedAt = DateTime.UtcNow;

        // TRANSLATION UPSERT
        var translation = size.Translations
            .FirstOrDefault(t => t.Language == request.Language);

        if (translation == null)
        {
            translation = _mapper.Map<SizeTranslation>(request);
            translation.SizeId = size.Id;
            size.Translations.Add(translation);
        }
        else
        {
            _mapper.Map(request, translation);
        }

        // SAVE
        _repo.Update(size);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<SizeResponseDto>(size, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
