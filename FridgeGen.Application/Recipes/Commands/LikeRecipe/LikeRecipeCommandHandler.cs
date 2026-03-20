using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Recipes.Commands.LikeRecipe;

public class LikeRecipeCommandHandler : IRequestHandler<LikeRecipeCommand, Unit>
{
    private readonly IAppDbContext _db;

    public LikeRecipeCommandHandler(IAppDbContext db) => _db = db;

    public async Task<Unit> Handle(LikeRecipeCommand request, CancellationToken cancellationToken)
    {
        var authorId = await _db.Recipes
            .Where(r => r.Id == request.RecipeId)
            .Select(r => r.AuthorId)
            .FirstOrDefaultAsync(cancellationToken);
        if (authorId == request.UserId) return Unit.Value;

        var exists = await _db.RecipeLikes.AnyAsync(l => l.RecipeId == request.RecipeId && l.UserId == request.UserId, cancellationToken);
        if (exists)
            _db.RecipeLikes.RemoveRange(_db.RecipeLikes.Where(l => l.RecipeId == request.RecipeId && l.UserId == request.UserId));
        else
            _db.RecipeLikes.Add(new RecipeLike { RecipeId = request.RecipeId, UserId = request.UserId });
        await _db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
