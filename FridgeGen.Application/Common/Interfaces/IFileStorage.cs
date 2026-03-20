namespace FridgeGen.Application.Common.Interfaces;

public interface IFileStorage
{
    Task<string> SaveFileAsync(Stream stream, string fileName, string folder, CancellationToken ct = default);
    Task DeleteFileAsync(string path, CancellationToken ct = default);
    string GetPublicUrl(string path);
}
