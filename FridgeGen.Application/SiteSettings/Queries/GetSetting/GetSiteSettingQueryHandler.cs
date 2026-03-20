using FridgeGen.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.SiteSettings.Queries.GetSetting;

public class GetSiteSettingQueryHandler : IRequestHandler<GetSiteSettingQuery, string?>
{
    private readonly IAppDbContext _db;

    public GetSiteSettingQueryHandler(IAppDbContext db) => _db = db;

    public async Task<string?> Handle(GetSiteSettingQuery request, CancellationToken cancellationToken)
    {
        var setting = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == request.Key, cancellationToken);
        return setting?.Value;
    }
}
