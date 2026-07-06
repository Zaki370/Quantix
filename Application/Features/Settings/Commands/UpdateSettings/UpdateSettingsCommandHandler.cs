using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Configuration;
using MediatR;

namespace Application.Features.Settings.Commands.UpdateSettings;

public class UpdateSettingsCommandHandler : IRequestHandler<UpdateSettingsCommand, bool>
{
    private readonly IAppSettingsRepositoryQuery _query;
    private readonly IAppSettingsRepositoryCommand _command;
    private readonly IUnitOfWork _uow;

    public UpdateSettingsCommandHandler(
        IAppSettingsRepositoryQuery query,
        IAppSettingsRepositoryCommand command,
        IUnitOfWork uow)
    {
        _query = query;
        _command = command;
        _uow = uow;
    }

    public async Task<bool> Handle(UpdateSettingsCommand request, CancellationToken cancellationToken)
    {
        var existing = await _query.ExistsAsync(request.Key);
        if (!existing)
        {
            var setting = new AppSetting
            {
                Key = request.Key,
                Value = request.Value,
                Type = "json",
                UpdatedAt = DateTime.UtcNow
            };

            await _command.AddSettingsAsync(setting);
        }
        else
        {
            var setting = await _query.GetByKeyAsync(request.Key);
            setting!.Value = request.Value;
            setting.UpdatedAt = DateTime.UtcNow;

            await _command.UpdateSettingsAsync(setting, cancellationToken);
        }

        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
