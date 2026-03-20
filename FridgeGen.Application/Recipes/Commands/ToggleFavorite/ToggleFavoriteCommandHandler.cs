using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Recipes.Commands.ToggleFavorite;

public class ToggleFavoriteCommandHandler : IRequestHandler<ToggleFavoriteCommand, Unit>
{
    private readonly IAppDbContext _db;

    public ToggleFavoriteCommandHandler(IAppDbContext db) => _db = db;

    public async Task<Unit> Handle(ToggleFavoriteCommand request, CancellationToken cancellationToken)
    {
        var exists = await _db.FavoriteRecipes.AnyAsync(f => f.RecipeId == request.RecipeId && f.UserId == request.UserId, cancellationToken);
        if (exists)
            _db.FavoriteRecipes.RemoveRange(_db.FavoriteRecipes.Where(f => f.RecipeId == request.RecipeId && f.UserId == request.UserId));
        else
            _db.FavoriteRecipes.Add(new FavoriteRecipe { RecipeId = request.RecipeId, UserId = request.UserId, AddedAt = DateTime.UtcNow });
        await _db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
