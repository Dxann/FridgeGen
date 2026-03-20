using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.DTOs;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Recipes.Queries.GetRecipeById;

public class GetRecipeByIdQueryHandler : IRequestHandler<GetRecipeByIdQuery, RecipeDetailDto?>
{
    private readonly IAppDbContext _db;

    public GetRecipeByIdQueryHandler(IAppDbContext db) => _db = db;

    public async Task<RecipeDetailDto?> Handle(GetRecipeByIdQuery request, CancellationToken cancellationToken)
    {
        var r = await _db.Recipes
            .AsNoTracking()
            .Where(x => x.Id == request.Id && (x.Status == RecipeStatus.Published || x.AuthorId == request.CurrentUserId))
            .Include(x => x.Author)
            .Include(x => x.Category)
            .Include(x => x.Images.OrderBy(i => i.OrderIndex))
            .Include(x => x.Ingredients).ThenInclude(i => i.Product)
            .Include(x => x.Steps.OrderBy(s => s.OrderIndex))
            .FirstOrDefaultAsync(cancellationToken);

        if (r == null) return null;

        var isLiked = request.CurrentUserId.HasValue && await _db.RecipeLikes.AnyAsync(l => l.RecipeId == r.Id && l.UserId == request.CurrentUserId.Value, cancellationToken);
        var isFav = request.CurrentUserId.HasValue && await _db.FavoriteRecipes.AnyAsync(f => f.RecipeId == r.Id && f.UserId == request.CurrentUserId.Value, cancellationToken);
        var isSubscribed = request.CurrentUserId.HasValue && await _db.Subscriptions.AnyAsync(s => s.FollowingId == r.AuthorId && s.SubscriberId == request.CurrentUserId.Value, cancellationToken);
        var viewsCount = await _db.RecipeViews.CountAsync(v => v.RecipeId == r.Id, cancellationToken);
        var likesCount = await _db.RecipeLikes.CountAsync(l => l.RecipeId == r.Id, cancellationToken);
        var commentsCount = await _db.RecipeComments.CountAsync(c => c.RecipeId == r.Id, cancellationToken);

        return new RecipeDetailDto
        {
            Id = r.Id,
            Title = r.Title,
            Description = r.Description,
            FullDescription = r.Description,
            DescriptionType = r.DescriptionType,
            TextDescription = r.TextDescription,
            CookingTimeMinutes = r.CookingTimeMinutes,
            CaloriesPerServing = r.CaloriesPerServing,
            ServingsCount = r.ServingsCount,
            Status = r.Status,
            LikesCount = likesCount,
            CommentsCount = commentsCount,
            ViewsCount = viewsCount,
            IsLikedByCurrentUser = isLiked,
            IsInFavorites = isFav,
            ImageUrls = r.Images.OrderBy(i => i.OrderIndex).Select(i => i.Url).ToList(),
            Author = new AuthorDto { Id = r.Author.Id, UserName = r.Author.UserName, DisplayName = r.Author.DisplayName, AvatarUrl = r.Author.AvatarUrl },
            IsSubscribedToAuthor = isSubscribed,
            IngredientsCount = r.Ingredients.Count,
            CategoryId = r.CategoryId,
            CategoryName = r.Category.Name,
            Ingredients = r.Ingredients.OrderBy(i => i.OrderIndex).Select(i => new IngredientDto
            {
                ProductId = i.ProductId,
                ProductName = i.Product != null ? i.Product.Name : (i.ProposedName ?? string.Empty),
                ProductIconUrl = i.Product != null ? i.Product.IconUrl : null,
                ProductUnit = i.Product != null ? i.Product.Unit : (i.ProposedUnit ?? string.Empty),
                Amount = i.Amount
            }).ToList(),
            Steps = r.Steps.OrderBy(s => s.OrderIndex).Select(s => new RecipeStepViewDto
            {
                OrderIndex = s.OrderIndex,
                Description = s.Description,
                ImageUrl = s.ImageUrl
            }).ToList()
        };
    }
}
