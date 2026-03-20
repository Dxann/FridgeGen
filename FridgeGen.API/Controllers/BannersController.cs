using FridgeGen.Application.Banners.Queries.GetBanners;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FridgeGen.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BannersController : ControllerBase
{
    private readonly IMediator _mediator;

    public BannersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetBanners(CancellationToken ct)
    {
        var list = await _mediator.Send(new GetBannersQuery(), ct);
        return Ok(list);
    }
}
