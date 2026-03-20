using MediatR;

namespace FridgeGen.Application.Recipes.Commands.RecordView;

public record RecordRecipeViewCommand(Guid RecipeId, Guid? UserId) : IRequest<Unit>;
