using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Users.Queries.GetUsers;

public record GetUsersQuery(int Page, int PageSize, string? Search, bool? IsBanned, bool? IsDeleted) : IRequest<Result<object>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<object>>
{
    public Task<Result<object>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = new object[] { };
        return Task.FromResult(Result<object>.Success(users));
    }
}
