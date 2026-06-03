using MediatR;

namespace Application.Features.Settings.Commands.UpdateSettings;

public class UpdateSettingsCommand : IRequest<bool>
{
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
}