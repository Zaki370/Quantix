using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Size.Dtos;
using AutoMapper;
using Domain.Entities.Classification;
using MediatR;

namespace Application.Features.Size.Commands.CreateSize;

public class CreateSizeCommandHandler
    : IRequestHandler<CreateSizeCommand, SizeResponseDto>
{
    private readonly ISizeRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateSizeCommandHandler(
        ISizeRepositoryCommand repo,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<SizeResponseDto> Handle(
        CreateSizeCommand request,
        CancellationToken cancellationToken)
    {
        // CREATE ENTITY
        var size = _mapper.Map<Domain.Entities.Classification.Size>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<SizeTranslation>(request);
        size.Translations.Add(translation);

        // SAVE
        await _repo.AddAsync(size, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<SizeResponseDto>(size, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
