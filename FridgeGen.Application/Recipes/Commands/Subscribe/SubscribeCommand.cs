using MediatR;

namespace FridgeGen.Application.Recipes.Commands.Subscribe;

public record SubscribeCommand(Guid SubscriberId, Guid FollowingId) : IRequest<Unit>;
