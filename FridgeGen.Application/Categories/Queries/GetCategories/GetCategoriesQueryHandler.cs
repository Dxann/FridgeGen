using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Categories.Queries.GetCategories;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<CategoryDto>>
{
    private readonly IAppDbContext _db;

    public GetCategoriesQueryHandler(IAppDbContext db) => _db = db;

    public async Task<List<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IconUrl = c.IconUrl,
                DisplayOrder = c.DisplayOrder,
                IsCalorieCalculator = c.IsCalorieCalculator
            })
            .ToListAsync(cancellationToken);
    }
}
