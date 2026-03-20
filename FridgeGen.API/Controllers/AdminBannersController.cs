using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/banners")]
public class AdminBannersController : ControllerBase
{
    private readonly IAppDbContext _db;
    private readonly IFileStorage _fileStorage;

    public AdminBannersController(IAppDbContext db, IFileStorage fileStorage)
    {
        _db = db;
        _fileStorage = fileStorage;
    }

    [HttpGet]
    public async Task<IActionResult> GetBanners([FromQuery] bool? isActive = null, CancellationToken ct = default)
    {
        var query = _db.Banners.AsNoTracking().AsQueryable();
        if (isActive.HasValue)
            query = query.Where(b => b.IsActive == isActive.Value);

        var list = await query
            .OrderBy(b => b.DisplayOrder)
            .Select(b => new
            {
                id = b.Id,
                title = b.Title,
                imageUrl = b.ImageUrl,
                redirectUrl = b.RedirectUrl,
                sortOrder = b.DisplayOrder,
                startDate = b.StartDate,
                endDate = b.EndDate,
                isActive = b.IsActive,
                createdAt = b.CreatedAt,
                updatedAt = b.UpdatedAt
            })
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> CreateBanner([FromForm] CreateBannerRequest request, CancellationToken ct)
    {
        if (request.Image == null)
            return BadRequest(new { error = "Image is required" });

        if (!IsAllowedImage(request.Image))
            return BadRequest(new { error = "Неверный формат изображения. Разрешены: jpg, jpeg, png, webp, heic, heif" });
        if (request.Image.Length > 10 * 1024 * 1024)
            return BadRequest(new { error = "Файл слишком большой. Максимум 10MB" });

        var imageUrl = await _fileStorage.SaveFileAsync(request.Image.OpenReadStream(), request.Image.FileName, "banners", ct);

        var banner = new Banner
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            ImageUrl = imageUrl,
            RedirectUrl = request.RedirectUrl ?? string.Empty,
            DisplayOrder = request.SortOrder,
            IsActive = request.IsActive,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Banners.Add(banner);
        await _db.SaveChangesAsync(ct);

        return Ok(new { message = "Баннер успешно создан", bannerId = banner.Id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBanner(Guid id, [FromForm] UpdateBannerRequest request, CancellationToken ct)
    {
        var banner = await _db.Banners.FindAsync(new object?[] { id }, ct);
        if (banner == null) return NotFound(new { error = "Banner not found" });

        banner.Title = request.Title;
        banner.RedirectUrl = request.RedirectUrl ?? string.Empty;
        banner.DisplayOrder = request.SortOrder;
        banner.IsActive = request.IsActive;
        banner.StartDate = request.StartDate;
        banner.EndDate = request.EndDate;
        banner.UpdatedAt = DateTime.UtcNow;

        if (request.Image != null)
        {
            if (!IsAllowedImage(request.Image))
                return BadRequest(new { error = "Неверный формат изображения. Разрешены: jpg, jpeg, png, webp, heic, heif" });
            if (request.Image.Length > 10 * 1024 * 1024)
                return BadRequest(new { error = "Файл слишком большой. Максимум 10MB" });

            var oldPath = banner.ImageUrl;
            var newUrl = await _fileStorage.SaveFileAsync(request.Image.OpenReadStream(), request.Image.FileName, "banners", ct);
            banner.ImageUrl = newUrl;
            if (!string.IsNullOrWhiteSpace(oldPath))
                await _fileStorage.DeleteFileAsync(oldPath, ct);
        }

        await _db.SaveChangesAsync(ct);
        return Ok(new { message = "Баннер успешно обновлен" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBanner(Guid id, CancellationToken ct)
    {
        var banner = await _db.Banners.FindAsync(new object?[] { id }, ct);
        if (banner == null) return NotFound(new { error = "Banner not found" });

        _db.Banners.Remove(banner);
        await _db.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(banner.ImageUrl))
            await _fileStorage.DeleteFileAsync(banner.ImageUrl, ct);

        return Ok(new { message = "Баннер успешно удален" });
    }

    private static bool IsAllowedImage(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return ext is ".jpg" or ".jpeg" or ".png" or ".webp" or ".heic" or ".heif";
    }
}

public class CreateBannerRequest
{
    public string Title { get; set; } = string.Empty;
    public string? RedirectUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public IFormFile? Image { get; set; }
}

public class UpdateBannerRequest : CreateBannerRequest { }
