using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Banners.Commands.CreateBanner;

public record CreateBannerCommand(string Title, string ImageUrl, string? RedirectUrl, int SortOrder, DateTime? StartDate, DateTime? EndDate, bool IsActive, string AdminId) : IRequest<Result>;

public class CreateBannerCommandHandler : IRequestHandler<CreateBannerCommand, Result>
{
    public Task<Result> Handle(CreateBannerCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
