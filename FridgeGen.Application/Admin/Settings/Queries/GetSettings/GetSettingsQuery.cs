using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Settings.Queries.GetSettings;

public record GetSettingsQuery : IRequest<Result<object>>;

public class GetSettingsQueryHandler : IRequestHandler<GetSettingsQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = new { };
        return Task.FromResult(Result<object>.Success(settings));
    }
}
