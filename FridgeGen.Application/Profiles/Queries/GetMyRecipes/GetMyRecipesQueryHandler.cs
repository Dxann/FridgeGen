using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Profiles.Queries.GetMyRecipes;

public class GetMyRecipesQueryHandler : IRequestHandler<GetMyRecipesQuery, List<RecipeCardDto>>
{
    private readonly IAppDbContext _db;

    public GetMyRecipesQueryHandler(IAppDbContext db) => _db = db;

    public async Task<List<RecipeCardDto>> Handle(GetMyRecipesQuery request, CancellationToken cancellationToken)
    {
        var recipes = await _db.Recipes
            .AsNoTracking()
            .Where(r => r.AuthorId == request.UserId)
            .Include(r => r.Author)
            .Include(r => r.Category)
            .Include(r => r.Images.OrderBy(i => i.OrderIndex))
            .Include(r => r.Ingredients).ThenInclude(i => i.Product)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                Recipe = r,
                LikesCount = r.Likes.Count,
                CommentsCount = _db.RecipeComments.Count(c => c.RecipeId == r.Id),
                ViewsCount = r.Views.Count,
                IsLiked = r.Likes.Any(l => l.UserId == request.UserId),
                IsFav = r.FavoritedBy.Any(f => f.UserId == request.UserId)
            })
            .ToListAsync(cancellationToken);

        return recipes.Select(x => new RecipeCardDto
        {
            Id = x.Recipe.Id,
            Title = x.Recipe.Title,
            Description = x.Recipe.Description.Length > 150 ? x.Recipe.Description[..150] + "…" : x.Recipe.Description,
            CookingTimeMinutes = x.Recipe.CookingTimeMinutes,
            CaloriesPerServing = x.Recipe.CaloriesPerServing,
            ServingsCount = x.Recipe.ServingsCount,
            Status = x.Recipe.Status,
            LikesCount = x.LikesCount,
            CommentsCount = x.CommentsCount,
            ViewsCount = x.ViewsCount,
            IsLikedByCurrentUser = x.IsLiked,
            IsInFavorites = x.IsFav,
            ImageUrls = x.Recipe.Images.OrderBy(i => i.OrderIndex).Select(i => i.Url).ToList(),
            Author = new AuthorDto { Id = x.Recipe.Author.Id, UserName = x.Recipe.Author.UserName, DisplayName = x.Recipe.Author.DisplayName, AvatarUrl = x.Recipe.Author.AvatarUrl },
            IsSubscribedToAuthor = false,
            IngredientsCount = x.Recipe.Ingredients.Count,
            Ingredients = x.Recipe.Ingredients
                .OrderBy(i => i.OrderIndex)
                .Select(i => new IngredientDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product != null ? i.Product.Name : (i.ProposedName ?? string.Empty),
                    ProductIconUrl = i.Product != null ? i.Product.IconUrl : null,
                    ProductUnit = i.Product != null ? i.Product.Unit : (i.ProposedUnit ?? string.Empty),
                    Amount = i.Amount
                })
                .ToList(),
            CategoryId = x.Recipe.CategoryId,
            CategoryName = x.Recipe.Category.Name
        }).ToList();
    }
}
