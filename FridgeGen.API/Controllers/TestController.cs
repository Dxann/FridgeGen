using Microsoft.AspNetCore.Mvc;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Test controller works!");
    }
    
    [HttpPost("echo")]
    public IActionResult Echo([FromBody] object data)
    {
        return Ok(new { received = data, message = "Echo successful" });
    }
    
    [HttpGet("dashboard-stats")]
    public IActionResult DashboardStats()
    {
        return Ok(new {
            totalUsers = 100,
            totalRecipes = 50,
            recipesOnModeration = 5,
            publishedRecipes = 45,
            bannedUsers = 2,
            totalLikes = 1500,
            activeUsersLastWeek = 25
        });
    }
}
