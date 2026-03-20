using FridgeGen.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace FridgeGen.Infrastructure.FileStorage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _basePath;
    private readonly string _baseUrl;

    public LocalFileStorage(IConfiguration configuration)
    {
        _basePath = configuration["FileStorage:Path"] ?? configuration["FILE_STORAGE_PATH"] ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        _baseUrl = configuration["FileStorage:BaseUrl"] ?? configuration["FILE_STORAGE_BASE_URL"] ?? "/uploads";
    }

    public async Task<string> SaveFileAsync(Stream stream, string fileName, string folder, CancellationToken ct = default)
    {
        var dir = Path.Combine(_basePath, folder);
        Directory.CreateDirectory(dir);
        var safeName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var fullPath = Path.Combine(dir, safeName);
        await using var fs = File.Create(fullPath);
        await stream.CopyToAsync(fs, ct);
        return $"{_baseUrl.TrimEnd('/')}/{folder}/{safeName}";
    }

    public Task DeleteFileAsync(string path, CancellationToken ct = default)
    {
        if (path.StartsWith(_baseUrl))
            path = path.Replace(_baseUrl, _basePath).Replace("/", Path.DirectorySeparatorChar.ToString());
        if (File.Exists(path))
            File.Delete(path);
        return Task.CompletedTask;
    }

    public string GetPublicUrl(string path) => path.StartsWith("http") ? path : $"{_baseUrl.TrimEnd('/')}/{path.TrimStart('/')}";
}
