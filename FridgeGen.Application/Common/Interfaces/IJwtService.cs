namespace FridgeGen.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(Guid userId, string userName);
    Guid? ValidateToken(string token);
}
