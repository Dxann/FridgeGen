using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Recipes.Commands.RecordView;

public class RecordRecipeViewCommandHandler : IRequestHandler<RecordRecipeViewCommand, Unit>
{
    private readonly IAppDbContext _db;

    public RecordRecipeViewCommandHandler(IAppDbContext db) => _db = db;

    public async Task<Unit> Handle(RecordRecipeViewCommand request, CancellationToken cancellationToken)
    {
        if (request.UserId.HasValue)
        {
            var exists = await _db.RecipeViews.AnyAsync(v => v.RecipeId == request.RecipeId && v.UserId == request.UserId, cancellationToken);
            if (exists) return Unit.Value;
        }
        else
        {
            return Unit.Value;
        }

        _db.RecipeViews.Add(new RecipeView
        {
            Id = Guid.NewGuid(),
            RecipeId = request.RecipeId,
            UserId = request.UserId,
            ViewedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
