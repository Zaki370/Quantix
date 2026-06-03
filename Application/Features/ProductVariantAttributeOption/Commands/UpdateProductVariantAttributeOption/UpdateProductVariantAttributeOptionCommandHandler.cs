using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.ProductVariantAttributeOption.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariantAttributeOption.Commands.UpdateProductVariantAttributeOption;

public class UpdateProductVariantAttributeOptionCommandHandler
    : IRequestHandler<UpdateProductVariantAttributeOptionCommand, ProductVariantAttributeOptionResponseDto>
{
    private readonly IProductVariantAttributeOptionRepositoryCommand _command;
    private readonly IProductVariantAttributeOptionRepositoryQuery _query;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateProductVariantAttributeOptionCommandHandler(
        IProductVariantAttributeOptionRepositoryCommand command,
        IProductVariantAttributeOptionRepositoryQuery query,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _command = command;
        _query = query;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ProductVariantAttributeOptionResponseDto> Handle(
        UpdateProductVariantAttributeOptionCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken);

        if (entity == null)
            throw new NotFoundException(ErrorCode.PRODUCTATTRIBUTEOPTION_NOT_FOUND);

        _mapper.Map(request, entity);

        _command.Update(entity);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductVariantAttributeOptionResponseDto>(entity);
    }
}
