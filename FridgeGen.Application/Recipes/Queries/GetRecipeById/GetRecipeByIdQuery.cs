using FridgeGen.Application.DTOs;
using MediatR;

namespace FridgeGen.Application.Recipes.Queries.GetRecipeById;

public record GetRecipeByIdQuery(Guid Id, Guid? CurrentUserId) : IRequest<RecipeDetailDto?>;
