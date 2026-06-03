using Application.Common.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Settings.Queries.GetSettings;

public class GetSettingsQueryHandler : IRequestHandler<GetSettingsQuery, string?>
{
    private readonly IAppSettingsRepositoryQuery _query;

    public GetSettingsQueryHandler(IAppSettingsRepositoryQuery query)
    {
        _query = query;
    }

    public async Task<string?> Handle(GetSettingsQuery request, CancellationToken cancellationToken)
    {
        var setting = await _query.GetByKeyAsync(request.Key);
        return setting?.Value; // JSON string
    }
}
