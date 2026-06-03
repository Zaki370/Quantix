using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.VariantImage.Commands.UpdateVariantImage;

public sealed class UpdateVariantImageCommandHandler
    : IRequestHandler<UpdateVariantImageCommand, bool>
{
    private readonly IVariantImageRepositoryQuery _query;
    private readonly IVariantImageRepositoryCommand _command;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateVariantImageCommandHandler(
        IVariantImageRepositoryQuery query,
        IVariantImageRepositoryCommand command,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _query = query;
        _command = command;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<bool> Handle(UpdateVariantImageCommand request, CancellationToken cancellationToken)
    {
        var image = await _query.GetByIdAsync(request.Id, cancellationToken);
        if (image is null)
            return false;

        // AutoMapper übernimmt das Setzen der Properties
        _mapper.Map(request, image);

        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
