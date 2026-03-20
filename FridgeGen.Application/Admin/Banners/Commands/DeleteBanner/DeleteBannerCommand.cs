using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Banners.Commands.DeleteBanner;

public record DeleteBannerCommand(Guid Id, string AdminId) : IRequest<Result>;

public class DeleteBannerCommandHandler : IRequestHandler<DeleteBannerCommand, Result>
{
    public Task<Result> Handle(DeleteBannerCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
