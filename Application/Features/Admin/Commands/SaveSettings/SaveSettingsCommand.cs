using MediatR;

namespace Application.Features.Admin.Commands.SaveSettings;

public class SaveSettingsCommand : IRequest<bool>
{
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
}

