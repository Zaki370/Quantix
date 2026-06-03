using MediatR;

namespace Application.Features.Admin.Queries.GetSettings;

public class GetSettingsQuery : IRequest<string?>
{
    public string Key { get; set; } = default!;
}

