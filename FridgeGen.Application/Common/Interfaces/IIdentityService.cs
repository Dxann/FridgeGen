namespace FridgeGen.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<(bool Success, Guid? UserId, string? Error)> RegisterAsync(string email, string userName, string password, CancellationToken ct = default);
    Task<(bool Success, Guid? UserId, string? Error)> LoginAsync(string emailOrUserName, string password, CancellationToken ct = default);
    Task<Domain.Entities.User?> GetUserByIdAsync(Guid userId, CancellationToken ct = default);
    Task<Domain.Entities.User?> GetUserByUserNameAsync(string userName, CancellationToken ct = default);
}
