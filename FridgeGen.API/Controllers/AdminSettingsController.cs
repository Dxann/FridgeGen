using FridgeGen.Application.Common.Interfaces;
using FridgeGen.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/settings")]
public class AdminSettingsController : ControllerBase
{
    private readonly IAppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public AdminSettingsController(IAppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetSettings(CancellationToken ct)
    {
        var list = await _db.SiteSettings.AsNoTracking().ToListAsync(ct);
        var dict = list.ToDictionary(s => s.Key, s => s.Value);
        return Ok(new { settings = dict });
    }

    [HttpPut]
    public async Task<IActionResult> PutAll([FromBody] PutAllSettingsRequest request, CancellationToken ct)
    {
        if (request.Settings == null)
            return BadRequest(new { error = "Settings payload is required" });

        foreach (var kv in request.Settings)
        {
            var key = kv.Key;
            var value = kv.Value ?? string.Empty;
            var entity = await _db.SiteSettings.FindAsync(new object?[] { key }, ct);
            if (entity == null)
            {
                _db.SiteSettings.Add(new SiteSetting { Key = key, Value = value, UpdatedAt = DateTime.UtcNow });
            }
            else
            {
                entity.Value = value;
                entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    [HttpPut("{key}")]
    public async Task<IActionResult> PutSingle(string key, [FromBody] PutSingleSettingRequest request, CancellationToken ct)
    {
        var value = request.Value ?? string.Empty;
        var entity = await _db.SiteSettings.FindAsync(new object?[] { key }, ct);
        if (entity == null)
        {
            _db.SiteSettings.Add(new SiteSetting { Key = key, Value = value, UpdatedAt = DateTime.UtcNow });
        }
        else
        {
            entity.Value = value;
            entity.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadFile([FromForm] IFormFile file, [FromForm] string key, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = "File is required" });

        // Проверяем, что это SVG файл
        if (!file.FileName.ToLower().EndsWith(".svg"))
            return BadRequest(new { error = "Only SVG files are allowed" });

        // Используем правильный путь для Docker
        var uploadsPath = "/app/uploads/settings";
        Directory.CreateDirectory(uploadsPath);

        // Генерируем уникальное имя файла
        var fileName = $"{key}_{Guid.NewGuid()}.svg";
        var filePath = Path.Combine(uploadsPath, fileName);

        // Сохраняем файл
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream, ct);
        }

        // Формируем URL для доступа к файлу
        var fileUrl = $"/uploads/settings/{fileName}";

        // Сохраняем URL в настройки
        var entity = await _db.SiteSettings.FindAsync(new object?[] { key }, ct);
        if (entity == null)
        {
            _db.SiteSettings.Add(new SiteSetting { Key = key, Value = fileUrl, UpdatedAt = DateTime.UtcNow });
        }
        else
        {
            entity.Value = fileUrl;
            entity.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);

        return Ok(new { url = fileUrl });
    }
}

public record PutAllSettingsRequest(Dictionary<string, string?> Settings);

public record PutSingleSettingRequest(string? Value);
