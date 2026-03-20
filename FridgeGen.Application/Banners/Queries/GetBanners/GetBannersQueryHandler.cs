using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Banners.Queries.GetBanners;

public class GetBannersQueryHandler : IRequestHandler<GetBannersQuery, List<BannerDto>>
{
    private readonly IAppDbContext _db;

    public GetBannersQueryHandler(IAppDbContext db) => _db = db;

    public async Task<List<BannerDto>> Handle(GetBannersQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return await _db.Banners
            .AsNoTracking()
            .Where(b => b.IsActive)
            .Where(b => (!b.StartDate.HasValue || b.StartDate.Value <= now) && (!b.EndDate.HasValue || b.EndDate.Value >= now))
            .OrderBy(b => b.DisplayOrder)
            .Select(b => new BannerDto
            {
                Id = b.Id,
                ImageUrl = b.ImageUrl,
                RedirectUrl = b.RedirectUrl,
                DisplayOrder = b.DisplayOrder
            })
            .ToListAsync(cancellationToken);
    }
}
