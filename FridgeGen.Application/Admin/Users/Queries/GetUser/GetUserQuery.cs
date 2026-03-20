using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Users.Queries.GetUser;

public record GetUserQuery(Guid Id) : IRequest<Result<object>>;

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = new { Id = request.Id };
        return Task.FromResult(Result<object>.Success(user));
    }
}
