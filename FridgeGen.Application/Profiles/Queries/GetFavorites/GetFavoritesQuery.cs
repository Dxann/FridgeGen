using FridgeGen.Application.DTOs;
using MediatR;

namespace FridgeGen.Application.Profiles.Queries.GetFavorites;

public record GetFavoritesQuery(Guid UserId, int Page, int PageSize) : IRequest<GetFavoritesResponse>;

public record GetFavoritesResponse(List<RecipeCardDto> Recipes, int TotalCount, bool HasMore);
