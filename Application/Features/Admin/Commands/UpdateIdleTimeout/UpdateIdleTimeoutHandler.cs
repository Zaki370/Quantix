using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Configuration;
using MediatR;

namespace Application.Features.Admin.Commands.UpdateIdleTimeout;

public class UpdateIdleTimeoutHandler : IRequestHandler<UpdateIdleTimeoutCommand>
{
    private readonly IAppSettingsRepositoryQuery _query;
    private readonly IAppSettingsRepositoryCommand _command;
    private readonly IUnitOfWork _uow;

    public UpdateIdleTimeoutHandler(
        IAppSettingsRepositoryQuery query,
        IAppSettingsRepositoryCommand command,
        IUnitOfWork uow)
    {
        _query = query;
        _command = command;
        _uow = uow;
    }

    public async Task Handle(UpdateIdleTimeoutCommand request, CancellationToken cancellationToken)
    {
        var existing = await _query.GetByKeyAsync("idle-timeout");

        if (existing is null)
        {
            var setting = new AppSetting
            {
                Key = "idle-timeout",
                Value = request.Minutes.ToString(),
                Type = "int",
                UpdatedAt = DateTime.UtcNow
            };

            await _command.AddAsync(setting);
        }
        else
        {
            existing.Value = request.Minutes.ToString();
            existing.UpdatedAt = DateTime.UtcNow;

            _command.Update(existing, cancellationToken);
        }

        await _uow.SaveChangesAsync(cancellationToken);
    }
}
