using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Products.Queries.GetProducts;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, List<ProductDto>>
{
    private readonly IAppDbContext _db;

    public GetProductsQueryHandler(IAppDbContext db) => _db = db;

    public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Products
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(p => p.Name.ToLower().Contains(request.Search.ToLower()));
        }

        query = query.OrderBy(p => p.Name);

        return await query
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Unit = p.Unit,
                IconUrl = p.IconUrl,
                ProductCategoryId = p.ProductCategoryId,
                DisplayOrder = p.DisplayOrder
            })
            .ToListAsync(cancellationToken);
    }
}
