using MediatR;

namespace Application.Features.Settings.Queries.GetSettings;

public class GetSettingsQuery : IRequest<string?>
{
    public string Key { get; set; } = default!;
}

