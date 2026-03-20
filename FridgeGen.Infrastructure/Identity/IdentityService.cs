using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly Data.AppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;

    public IdentityService(Data.AppDbContext db, IPasswordHasher passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public async Task<(bool Success, Guid? UserId, string? Error)> RegisterAsync(string email, string userName, string password, CancellationToken ct = default)
    {
        var normalizedEmail = email.ToUpperInvariant();
        var normalizedUserName = userName.ToUpperInvariant();
        if (await _db.Users.AnyAsync(u => u.NormalizedEmail == normalizedEmail, ct))
            return (false, null, "Email уже используется");
        if (await _db.Users.AnyAsync(u => u.NormalizedUserName == normalizedUserName, ct))
            return (false, null, "Имя пользователя уже занято");

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = userName,
            NormalizedUserName = normalizedUserName,
            Email = email,
            NormalizedEmail = normalizedEmail,
            DisplayName = userName, // Set displayName to userName by default
            AvatarUrl = "/icons/default-avatar.svg",
            PasswordHash = _passwordHasher.Hash(password),
            CreatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return (true, user.Id, null);
    }

    public async Task<(bool Success, Guid? UserId, string? Error)> LoginAsync(string emailOrUserName, string password, CancellationToken ct = default)
    {
        var normalized = emailOrUserName.ToUpperInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u =>
            u.NormalizedEmail == normalized || u.NormalizedUserName == normalized, ct);
        if (user == null || user.IsBanned || user.IsDeleted)
            return (false, null, "Неверный логин или пароль");
        if (!_passwordHasher.Verify(password, user.PasswordHash))
            return (false, null, "Неверный логин или пароль");

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return (true, user.Id, null);
    }

    public async Task<User?> GetUserByIdAsync(Guid userId, CancellationToken ct = default) =>
        await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);

    public async Task<User?> GetUserByUserNameAsync(string userName, CancellationToken ct = default) =>
        await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.NormalizedUserName == userName.ToUpperInvariant(), ct);
}
