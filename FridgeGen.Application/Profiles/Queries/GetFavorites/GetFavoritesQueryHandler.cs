using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.DTOs;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Profiles.Queries.GetFavorites;

public class GetFavoritesQueryHandler : IRequestHandler<GetFavoritesQuery, GetFavoritesResponse>
{
    private readonly IAppDbContext _db;

    public GetFavoritesQueryHandler(IAppDbContext db) => _db = db;

    public async Task<GetFavoritesResponse> Handle(GetFavoritesQuery request, CancellationToken cancellationToken)
    {
        var query = _db.FavoriteRecipes
            .AsNoTracking()
            .Where(f => f.UserId == request.UserId)
            .Include(f => f.Recipe)
            .ThenInclude(r => r!.Author)
            .Include(f => f.Recipe)
            .ThenInclude(r => r!.Category)
            .Include(f => f.Recipe)
            .ThenInclude(r => r!.Images.OrderBy(i => i.OrderIndex))
            .Where(f => f.Recipe.Status == RecipeStatus.Published)
            .OrderByDescending(f => f.AddedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(f => new
            {
                Recipe = f.Recipe,
                LikesCount = f.Recipe!.Likes.Count,
                CommentsCount = _db.RecipeComments.Count(c => c.RecipeId == f.Recipe!.Id),
                ViewsCount = f.Recipe.Views.Count,
                IsLiked = f.Recipe.Likes.Any(l => l.UserId == request.UserId),
                IsSubscribed = f.Recipe.Author!.Followers.Any(s => s.SubscriberId == request.UserId)
            })
            .ToListAsync(cancellationToken);

        var recipeDtos = items.Select(x => new RecipeCardDto
        {
            Id = x.Recipe!.Id,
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
            IsInFavorites = true,
            ImageUrls = x.Recipe.Images.OrderBy(i => i.OrderIndex).Select(i => i.Url).ToList(),
            Author = new AuthorDto { Id = x.Recipe.Author!.Id, UserName = x.Recipe.Author.UserName, AvatarUrl = x.Recipe.Author.AvatarUrl },
            IsSubscribedToAuthor = x.IsSubscribed,
            IngredientsCount = x.Recipe.Ingredients.Count,
            CategoryId = x.Recipe.CategoryId,
            CategoryName = x.Recipe.Category!.Name
        }).ToList();

        return new GetFavoritesResponse(recipeDtos, totalCount, (request.Page * request.PageSize) < totalCount);
    }
}
