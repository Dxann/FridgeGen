using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, CreateProductResult>
{
    private readonly IAppDbContext _db;

    public CreateProductCommandHandler(IAppDbContext db) => _db = db;

    public async Task<CreateProductResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Unit = request.Unit,
            IconUrl = request.IconUrl,
            ProductCategoryId = request.ProductCategoryId
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync(cancellationToken);

        return new CreateProductResult(true, product.Id, null);
    }
}
