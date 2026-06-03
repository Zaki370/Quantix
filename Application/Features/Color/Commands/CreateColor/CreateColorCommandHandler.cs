using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Color.Dtos;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Color.Commands.CreateColor;

public class CreateColorCommandHandler
    : IRequestHandler<CreateColorCommand, ColorResponseDto>
{
    private readonly IColorRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateColorCommandHandler(
        IColorRepositoryCommand repo,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ColorResponseDto> Handle(
        CreateColorCommand request,
        CancellationToken cancellationToken)
    {
        // CREATE ENTITY
        var color = _mapper.Map<Domain.Entities.Color>(request);

        // CREATE TRANSLATION
        var translation = _mapper.Map<ColorTranslation>(request);
        color.Translations.Add(translation);

        // SAVE
        await _repo.AddAsync(color, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // RESPONSE (mit Fallback)
        return _mapper.Map<ColorResponseDto>(color, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
