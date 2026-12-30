using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.ProductAddress.Commands;

namespace OnlineShop.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ProductAddressController(IMediator mediator) : ControllerBase
{
    [HttpPost("Create")]
    public async Task<IActionResult> CreateProductAddress([FromBody] CreateProductAddressCommand request,CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        return Ok(result);
    }

    [HttpPatch("Update")]
    public async Task<IActionResult> UpdateProductAddress([FromBody] UpdateProductAddressCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        return Ok(result);
    }
}