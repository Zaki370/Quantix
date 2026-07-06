using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Roles.Dtos;
using AutoMapper;
using Domain.Entities;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;

namespace Application.Features.Roles.Commands.CreateRole;

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, RoleDto>
{
    private readonly IRoleRepositoryQuery _roleQuery;
    private readonly IRoleRepositoryCommand _roleCommand;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateRoleCommandHandler(
        IRoleRepositoryQuery roleQuery,
        IRoleRepositoryCommand roleCommand,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _roleQuery = roleQuery;
        _roleCommand = roleCommand;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        if (await _roleQuery.ExistsByNameAsync(request.Name, cancellationToken))
            throw new ValidationException(ErrorCode.ROLE_ALREADY_EXISTS);

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            IsSystem = false
        };

        foreach (var permName in request.Permissions)
        {
            if (Enum.TryParse<Permission>(permName, out var perm))
                role.RolePermissions.Add(new RolePermission { RoleId = role.Id, Permission = perm });
        }

        await _roleCommand.AddAsync(role, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<RoleDto>(role);
    }
}
