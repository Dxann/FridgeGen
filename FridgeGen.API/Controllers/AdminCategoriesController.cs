using Microsoft.AspNetCore.Mvc;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/categories")]
public class AdminCategoriesSimpleController : ControllerBase
{
    [HttpGet]
    public IActionResult GetCategories()
    {
        return Ok(new[] {
            new { 
                id = "1", 
                name = "Завтраки", 
                description = "Утренние блюда",
                color = "#FF9800",
                icon = "breakfast",
                sortOrder = 1, 
                isSpecial = false,
                recipesCount = 25
            },
            new { 
                id = "2", 
                name = "Обеды", 
                description = "Основные блюда",
                color = "#4CAF50",
                icon = "lunch",
                sortOrder = 2, 
                isSpecial = false,
                recipesCount = 42
            },
            new { 
                id = "3", 
                name = "Калькулятор калорий", 
                description = "Специальная категория для расчета калорий",
                color = "#9C27B0",
                icon = "calculator",
                sortOrder = 100, 
                isSpecial = true,
                recipesCount = 8
            }
        });
    }

    [HttpPost]
    public IActionResult CreateCategory([FromBody] CreateCategoryRequest request)
    {
        return Ok(new { message = "Категория успешно создана", categoryId = Guid.NewGuid().ToString() });
    }

    [HttpPut("{id}")]
    public IActionResult UpdateCategory(string id, [FromBody] UpdateCategoryRequest request)
    {
        return Ok(new { message = "Категория успешно обновлена" });
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteCategory(string id)
    {
        return Ok(new { message = "Категория успешно удалена" });
    }
}

public record CreateCategoryRequest(string Name, string Description, int SortOrder, bool IsSpecial, string IconUrl);
public record UpdateCategoryRequest(string Name, string Description, int SortOrder, bool IsSpecial, string IconUrl);
