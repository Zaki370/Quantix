using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Admin.Commands.SaveSettings;
using Domain.Entities;
using Domain.Entities.Configuration;
using MediatR;

public class SaveSettingsHandler : IRequestHandler<SaveSettingsCommand, bool>
{
    private readonly IAppSettingsRepositoryQuery _query;
    private readonly IAppSettingsRepositoryCommand _command;
    private readonly IUnitOfWork _uow;

    public SaveSettingsHandler(
        IAppSettingsRepositoryQuery query,
        IAppSettingsRepositoryCommand command,
        IUnitOfWork uow)
    {
        _query = query;
        _command = command;
        _uow = uow;
    }

    public async Task<bool> Handle(SaveSettingsCommand request, CancellationToken cancellationToken)
    {
        var existing = await _query.GetByKeyAsync(request.Key);

        if (existing is null)
        {
            var setting = new AppSetting
            {
                Key = request.Key,
                Value = request.Value,
                Type = "json",
                UpdatedAt = DateTime.UtcNow
            };

            await _command.AddAsync(setting);
        }
        else
        {
            existing.Value = request.Value;
            existing.UpdatedAt = DateTime.UtcNow;

            _command.Update(existing, cancellationToken);
        }

        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
