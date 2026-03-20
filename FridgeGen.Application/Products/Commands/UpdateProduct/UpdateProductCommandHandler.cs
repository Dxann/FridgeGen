using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, UpdateProductResult>
{
    private readonly IAppDbContext _db;

    public UpdateProductCommandHandler(IAppDbContext db) => _db = db;

    public async Task<UpdateProductResult> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _db.Products.FindAsync(request.Id);
        if (product == null)
            return new UpdateProductResult(false, "Product not found");

        product.Name = request.Name;
        product.Unit = request.Unit;
        product.IconUrl = request.IconUrl;
        product.ProductCategoryId = request.ProductCategoryId;

        await _db.SaveChangesAsync(cancellationToken);
        return new UpdateProductResult(true, null);
    }
}
