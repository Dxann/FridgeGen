using FridgeGen.Application.DTOs;
using MediatR;

namespace FridgeGen.Application.Profiles.Queries.GetMyRecipes;

public record GetMyRecipesQuery(Guid UserId) : IRequest<List<RecipeCardDto>>;
