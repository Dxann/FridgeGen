using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Banners.Commands.UpdateBanner;

public record UpdateBannerCommand(Guid Id, string Title, string ImageUrl, string? RedirectUrl, int SortOrder, DateTime? StartDate, DateTime? EndDate, bool IsActive, string AdminId) : IRequest<Result>;

public class UpdateBannerCommandHandler : IRequestHandler<UpdateBannerCommand, Result>
{
    public Task<Result> Handle(UpdateBannerCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
