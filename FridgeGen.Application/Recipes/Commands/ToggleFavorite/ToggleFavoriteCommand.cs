using MediatR;

namespace FridgeGen.Application.Recipes.Commands.ToggleFavorite;

public record ToggleFavoriteCommand(Guid RecipeId, Guid UserId) : IRequest<Unit>;
