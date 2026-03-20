using Microsoft.AspNetCore.Mvc;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/notifications")]
public class AdminNotificationsSimpleController : ControllerBase
{
    [HttpGet]
    public IActionResult GetNotifications()
    {
        return Ok(new { notifications = Array.Empty<object>(), totalPages = 1 });
    }

    [HttpPost("{id}/read")]
    public IActionResult MarkAsRead(string id)
    {
        return Ok(new { message = $"Уведомление {id} отмечено как прочитанное" });
    }
}
