using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Settings.Commands.UpdateSettings;

public record UpdateSettingsCommand(Dictionary<string, string> Settings, string AdminId) : IRequest<Result>;

public class UpdateSettingsCommandHandler : IRequestHandler<UpdateSettingsCommand, Result>
{
    public Task<Result> Handle(UpdateSettingsCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
