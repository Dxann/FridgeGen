using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.DTOs;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Recipes.Queries.GetRecipes;

public class GetRecipesQueryHandler : IRequestHandler<GetRecipesQuery, GetRecipesResponse>
{
    private readonly IAppDbContext _db;

    public GetRecipesQueryHandler(IAppDbContext db) => _db = db;

    public async Task<GetRecipesResponse> Handle(GetRecipesQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Recipes
            .AsNoTracking()
            .Where(r => r.Status == RecipeStatus.Published)
            .Include(r => r.Author).ThenInclude(a => a.Followers)
            .Include(r => r.Category)
            .Include(r => r.Images.OrderBy(i => i.OrderIndex))
            .Include(r => r.Ingredients).ThenInclude(i => i.Product)
            .Include(r => r.Likes)
            .Include(r => r.FavoritedBy)
            .Include(r => r.Views)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(r => r.Title.ToLower().Contains(search));
        }

        if (request.CategoryId.HasValue)
            query = query.Where(r => r.CategoryId == request.CategoryId.Value);

        if (request.ProductIds is { Count: > 0 })
        {
            query = query.Where(r => r.RecipeProducts.Any(rp => request.ProductIds.Contains(rp.ProductId)));
        }

        if (request.MaxCalories.HasValue)
            query = query.Where(r => r.CaloriesPerServing != null && r.CaloriesPerServing <= request.MaxCalories.Value);

        if (request.MaxCookingTimeMinutes.HasValue)
            query = query.Where(r => r.CookingTimeMinutes <= request.MaxCookingTimeMinutes.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        query = request.SortBy == "Newest"
            ? query.OrderByDescending(r => r.PublishedAt ?? r.CreatedAt)
            : query.OrderByDescending(r => r.Likes.Count);

        var recipes = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(r => new
            {
                Recipe = r,
                LikesCount = r.Likes.Count,
                CommentsCount = _db.RecipeComments.Count(c => c.RecipeId == r.Id),
                ViewsCount = r.Views.Count,
                IsLiked = request.CurrentUserId != null && r.Likes.Any(l => l.UserId == request.CurrentUserId),
                IsFav = request.CurrentUserId != null && r.FavoritedBy.Any(f => f.UserId == request.CurrentUserId),
                IsSubscribed = request.CurrentUserId != null && r.Author.Followers.Any(s => s.SubscriberId == request.CurrentUserId)
            })
            .ToListAsync(cancellationToken);

        var recipeDtos = recipes.Select(x => new RecipeCardDto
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
            Author = new AuthorDto
            {
                Id = x.Recipe.Author.Id,
                UserName = x.Recipe.Author.UserName,
                DisplayName = x.Recipe.Author.DisplayName,
                AvatarUrl = x.Recipe.Author.AvatarUrl
            },
            IsSubscribedToAuthor = x.IsSubscribed,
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

        return new GetRecipesResponse
        {
            Recipes = recipeDtos,
            TotalCount = totalCount,
            HasMore = (request.Page * request.PageSize) < totalCount
        };
    }
}
