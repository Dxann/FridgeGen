using MediatR;
using FridgeGen.Application.Common;

namespace FridgeGen.Application.Admin.Settings.Commands.UpdateSetting;

public record UpdateSettingCommand(string Key, string Value, string AdminId) : IRequest<Result>;

public class UpdateSettingCommandHandler : IRequestHandler<UpdateSettingCommand, Result>
{
    public Task<Result> Handle(UpdateSettingCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Success());
    }
}
