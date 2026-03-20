using FridgeGen.API.Middleware;
using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Application.Profiles.Queries.GetFavorites;
using FridgeGen.Application.Profiles.Queries.GetMyRecipes;
using FridgeGen.Application.Profiles.Queries.GetProfile;
using FridgeGen.Application.Recipes.Commands.Subscribe;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfilesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IFileStorage _fileStorage;

    public ProfilesController(IMediator mediator, IAppDbContext db, IPasswordHasher passwordHasher, IFileStorage fileStorage)
    {
        _mediator = mediator;
        _db = db;
        _passwordHasher = passwordHasher;
        _fileStorage = fileStorage;
    }

    [HttpGet("{userName}")]
    public async Task<IActionResult> GetProfile(string userName, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        var profile = await _mediator.Send(new GetProfileQuery(userName, userId), ct);
        if (profile == null) return NotFound();
        return Ok(profile);
    }

    [HttpGet("{userName}/followers")]
    public async Task<IActionResult> GetFollowers(string userName, CancellationToken ct)
    {
        var currentUserId = HttpContext.GetUserId();

        var normalized = (userName ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalized)) return BadRequest(new { error = "UserName is required" });

        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.NormalizedUserName == normalized, ct);
        if (user == null) return NotFound(new { error = "User not found" });

        var followers = await _db.Users
            .Where(u => _db.Subscriptions.Any(s => s.FollowingId == user.Id && s.SubscriberId == u.Id))
            .Select(u => new
            {
                id = u.Id,
                userName = u.UserName,
                displayName = u.DisplayName,
                avatarUrl = u.AvatarUrl,
                isSubscribedByCurrentUser = currentUserId.HasValue && _db.Subscriptions.Any(s => s.SubscriberId == currentUserId.Value && s.FollowingId == u.Id)
            })
            .OrderBy(x => x.userName)
            .ToListAsync(ct);

        return Ok(new { users = followers });
    }

    [HttpGet("{userName}/following")]
    public async Task<IActionResult> GetFollowingForUser(string userName, CancellationToken ct)
    {
        var currentUserId = HttpContext.GetUserId();

        var normalized = (userName ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalized)) return BadRequest(new { error = "UserName is required" });

        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.NormalizedUserName == normalized, ct);
        if (user == null) return NotFound(new { error = "User not found" });

        var following = await _db.Users
            .Where(u => _db.Subscriptions.Any(s => s.SubscriberId == user.Id && s.FollowingId == u.Id))
            .Select(u => new
            {
                id = u.Id,
                userName = u.UserName,
                displayName = u.DisplayName,
                avatarUrl = u.AvatarUrl,
                isSubscribedByCurrentUser = currentUserId.HasValue && _db.Subscriptions.Any(s => s.SubscriberId == currentUserId.Value && s.FollowingId == u.Id)
            })
            .OrderBy(x => x.userName)
            .ToListAsync(ct);

        return Ok(new { users = following });
    }

    [Authorize]
    [HttpGet("me/recipes")]
    public async Task<IActionResult> GetMyRecipes(CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        var list = await _mediator.Send(new GetMyRecipesQuery(userId.Value), ct);
        return Ok(list);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var user = await _db.Users.FindAsync(new object?[] { userId.Value }, ct);
        if (user == null) return Unauthorized();

        return Ok(new { userName = user.UserName, displayName = user.DisplayName, email = user.Email, avatarUrl = user.AvatarUrl });
    }

    [Authorize]
    [HttpPost("me/avatar")]
    public async Task<IActionResult> UploadAvatar([FromForm] UploadAvatarRequest request, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        if (request.Avatar == null) return BadRequest(new { error = "Файл не выбран" });

        if (!IsAllowedImage(request.Avatar))
            return BadRequest(new { error = "Неверный формат изображения. Разрешены: jpg, jpeg, png, webp, heic, heif" });
        if (request.Avatar.Length > 10 * 1024 * 1024)
            return BadRequest(new { error = "Файл слишком большой. Максимум 10MB" });

        var user = await _db.Users.FindAsync(new object?[] { userId.Value }, ct);
        if (user == null) return Unauthorized();

        var oldUrl = user.AvatarUrl;
        var url = await _fileStorage.SaveFileAsync(request.Avatar.OpenReadStream(), request.Avatar.FileName, "avatars", ct);
        user.AvatarUrl = url;
        await _db.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(oldUrl))
            await _fileStorage.DeleteFileAsync(oldUrl, ct);

        return Ok(new { avatarUrl = url });
    }

    private static bool IsAllowedImage(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return ext is ".jpg" or ".jpeg" or ".png" or ".webp" or ".heic" or ".heif";
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateMeRequest request, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var user = await _db.Users.FindAsync(new object?[] { userId.Value }, ct);
        if (user == null) return Unauthorized();

        var newUserName = (request.UserName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(newUserName))
            return BadRequest(new { error = "Имя пользователя не может быть пустым" });

        var normalized = newUserName.ToUpperInvariant();
        var exists = await _db.Users.AnyAsync(u => u.Id != user.Id && u.NormalizedUserName == normalized, ct);
        if (exists)
            return BadRequest(new { error = "Имя пользователя уже занято" });

        user.UserName = newUserName;
        user.NormalizedUserName = normalized;
        user.DisplayName = string.IsNullOrWhiteSpace(request.DisplayName) ? null : request.DisplayName.Trim();

        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    [Authorize]
    [HttpPost("me/change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var user = await _db.Users.FindAsync(new object?[] { userId.Value }, ct);
        if (user == null) return Unauthorized();

        if (!_passwordHasher.Verify(request.CurrentPassword ?? string.Empty, user.PasswordHash))
            return BadRequest(new { error = "Неверный текущий пароль" });

        if (string.IsNullOrWhiteSpace(request.NewPassword))
            return BadRequest(new { error = "Новый пароль не может быть пустым" });

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    [Authorize]
    [HttpGet("me/favorites")]
    public async Task<IActionResult> GetFavorites([FromQuery] int page = 1, [FromQuery] int pageSize = 6, CancellationToken ct = default)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        var result = await _mediator.Send(new GetFavoritesQuery(userId.Value, page, pageSize), ct);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest request, CancellationToken ct)
    {
        var userId = HttpContext.GetUserId();
        if (!userId.HasValue) return Unauthorized();
        await _mediator.Send(new SubscribeCommand(userId.Value, request.FollowingId), ct);
        return Ok();
    }
}

public record SubscribeRequest(Guid FollowingId);

public record UpdateMeRequest(string? UserName, string? DisplayName);

public record ChangePasswordRequest(string? CurrentPassword, string? NewPassword);

public class UploadAvatarRequest
{
    public IFormFile? Avatar { get; set; }
}
