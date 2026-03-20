using FridgeGen.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Products.Commands.DeleteProduct;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, DeleteProductResult>
{
    private readonly IAppDbContext _db;

    public DeleteProductCommandHandler(IAppDbContext db) => _db = db;

    public async Task<DeleteProductResult> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        if (product == null)
            return new DeleteProductResult(false, "Product not found");

        var usedInRecipes = await _db.RecipeIngredients.AnyAsync(i => i.ProductId == request.Id, cancellationToken);
        if (usedInRecipes)
            return new DeleteProductResult(false, "Нельзя удалить продукт: он используется в рецептах");

        _db.Products.Remove(product);
        await _db.SaveChangesAsync(cancellationToken);

        return new DeleteProductResult(true, null);
    }
}
