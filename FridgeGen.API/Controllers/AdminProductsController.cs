using Microsoft.AspNetCore.Mvc;
using MediatR;
using FridgeGen.Application.Products.Commands.CreateProduct;
using FridgeGen.Application.Products.Commands.UpdateProduct;
using FridgeGen.Application.Products.Commands.DeleteProduct;
using FridgeGen.Application.Products.Queries.GetProducts;
using FridgeGen.API.Authorization;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/admin/products")]
public class AdminProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminProductsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] string? search)
    {
        var products = await _mediator.Send(new GetProductsQuery { Search = search });
        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
    {
        Guid? categoryId = null;
        if (!string.IsNullOrEmpty(request.CategoryId))
        {
            if (!Guid.TryParse(request.CategoryId, out var parsedId))
                return BadRequest(new { error = "Invalid CategoryId format" });
            categoryId = parsedId;
        }

        var command = new CreateProductCommand
        {
            Name = request.Name,
            Unit = request.Unit,
            IconUrl = request.IconUrl,
            ProductCategoryId = categoryId
        };

        var result = await _mediator.Send(command);
        
        if (result.Success)
            return Ok(new { message = "Продукт успешно создан", productId = result.ProductId });
        
        return BadRequest(new { error = result.Error });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(string id, [FromBody] UpdateProductRequest request)
    {
        if (!Guid.TryParse(id, out var productId))
            return BadRequest(new { error = "Invalid product ID format" });

        Guid? categoryId = null;
        if (!string.IsNullOrEmpty(request.CategoryId))
        {
            if (!Guid.TryParse(request.CategoryId, out var parsedId))
                return BadRequest(new { error = "Invalid CategoryId format" });
            categoryId = parsedId;
        }

        var command = new UpdateProductCommand
        {
            Id = productId,
            Name = request.Name,
            Unit = request.Unit,
            IconUrl = request.IconUrl,
            ProductCategoryId = categoryId
        };

        var result = await _mediator.Send(command);
        
        if (result.Success)
            return Ok(new { message = "Продукт успешно обновлен" });
        
        return BadRequest(new { error = result.Error });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(string id)
    {
        if (!Guid.TryParse(id, out var productId))
            return BadRequest(new { error = "Invalid product ID format" });

        var command = new DeleteProductCommand { Id = productId };
        var result = await _mediator.Send(command);
        
        if (result.Success)
            return Ok(new { message = "Продукт успешно удален" });
        
        return BadRequest(new { error = result.Error });
    }
}

public record CreateProductRequest(string Name, string Unit, string? IconUrl, string? CategoryId);
public record UpdateProductRequest(string Name, string Unit, string? IconUrl, string? CategoryId);
