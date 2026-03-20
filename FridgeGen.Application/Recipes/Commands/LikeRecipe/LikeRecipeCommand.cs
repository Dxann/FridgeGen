using MediatR;

namespace FridgeGen.Application.Recipes.Commands.LikeRecipe;

public record LikeRecipeCommand(Guid RecipeId, Guid UserId) : IRequest<Unit>;
