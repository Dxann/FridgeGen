using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.DTOs;
using FridgeGen.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Application.Profiles.Queries.GetProfile;

public class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, ProfileDto?>
{
    private readonly IAppDbContext _db;

    public GetProfileQueryHandler(IAppDbContext db) => _db = db;

    public async Task<ProfileDto?> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.NormalizedUserName == request.UserName.ToUpperInvariant() && !u.IsDeleted && !u.IsBanned, cancellationToken);
        if (user == null) return null;

        var followersCount = await _db.Subscriptions.CountAsync(s => s.FollowingId == user.Id, cancellationToken);
        var followingCount = await _db.Subscriptions.CountAsync(s => s.SubscriberId == user.Id, cancellationToken);
        var isSubscribed = request.CurrentUserId.HasValue && await _db.Subscriptions.AnyAsync(s => s.FollowingId == user.Id && s.SubscriberId == request.CurrentUserId.Value, cancellationToken);

        var publishedRecipes = await _db.Recipes
            .AsNoTracking()
            .Where(r => r.AuthorId == user.Id && r.Status == RecipeStatus.Published)
            .Include(r => r.Author)
            .Include(r => r.Category)
            .Include(r => r.Images.OrderBy(i => i.OrderIndex))
            .Include(r => r.Ingredients).ThenInclude(i => i.Product)
            .OrderByDescending(r => r.PublishedAt ?? r.CreatedAt)
            .Select(r => new
            {
                Recipe = r,
                LikesCount = r.Likes.Count,
                CommentsCount = _db.RecipeComments.Count(c => c.RecipeId == r.Id),
                ViewsCount = r.Views.Count,
                IsLiked = request.CurrentUserId != null && r.Likes.Any(l => l.UserId == request.CurrentUserId),
                IsFav = request.CurrentUserId != null && r.FavoritedBy.Any(f => f.UserId == request.CurrentUserId),
                IsSubscribed = isSubscribed
            })
            .ToListAsync(cancellationToken);

        var recipeDtos = publishedRecipes.Select(x => new RecipeCardDto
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

        return new ProfileDto
        {
            Id = user.Id,
            UserName = user.UserName,
            DisplayName = user.DisplayName,
            AvatarUrl = user.AvatarUrl,
            Bio = user.Bio,
            FollowersCount = followersCount,
            FollowingCount = followingCount,
            IsSubscribedByCurrentUser = isSubscribed,
            PublishedRecipes = recipeDtos
        };
    }
}
