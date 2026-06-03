using Application.Common.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Admin.Queries.GetSettings;

public class GetSettingsHandler : IRequestHandler<GetSettingsQuery, string?>
{
    private readonly IAppSettingsRepositoryQuery _query;

    public GetSettingsHandler(IAppSettingsRepositoryQuery query)
    {
        _query = query;
    }

    public async Task<string?> Handle(GetSettingsQuery request, CancellationToken cancellationToken)
    {
        var setting = await _query.GetByKeyAsync(request.Key);
        return setting?.Value; // JSON string
    }
}
