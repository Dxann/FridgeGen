using Microsoft.AspNetCore.Mvc;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/admins")]
public class AdminAdminsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAdmins()
    {
        return Ok(new[] {
            new { 
                id = "1", 
                login = "Dxan", 
                permissions = 31, // Все права
                isActive = true,
                createdAt = "2024-01-01T00:00:00Z",
                lastLoginAt = "2024-01-30T18:00:00Z"
            }
        });
    }

    [HttpPost]
    public IActionResult CreateAdmin([FromBody] CreateAdminRequest request)
    {
        return Ok(new { message = "Администратор успешно создан", adminId = Guid.NewGuid().ToString() });
    }

    [HttpPut("{id}/permissions")]
    public IActionResult UpdateAdminPermissions(string id, [FromBody] UpdatePermissionsRequest request)
    {
        return Ok(new { message = "Права доступа успешно обновлены" });
    }

    [HttpPost("{id}/ban")]
    public IActionResult BanAdmin(string id, [FromBody] BanRequest request)
    {
        return Ok(new { message = "Администратор заблокирован" });
    }

    [HttpPost("{id}/unban")]
    public IActionResult UnbanAdmin(string id)
    {
        return Ok(new { message = "Администратор разблокирован" });
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteAdmin(string id)
    {
        return Ok(new { message = "Администратор удален" });
    }
}

public record CreateAdminRequest(string Login, string Password, int Permissions);
public record UpdatePermissionsRequest(int Permissions);
public record BanRequest(string Reason);
