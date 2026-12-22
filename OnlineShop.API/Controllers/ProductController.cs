using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Product.Commands;
using OnlineShop.Application.Product.Queries;

namespace OnlineShop.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController(IMediator mediator) : ControllerBase
{
    [Authorize(Roles = "Seller")]
    [HttpPost("Create")]
    public async Task<IActionResult> Create(CreateProductCommand request, CancellationToken ct)
    {
        var result = await  mediator.Send(request, ct);
        
        return Ok(result);
    }

    [Authorize(Roles = "Seller")]
    [HttpPatch("Update")]
    public async Task<IActionResult> Update(UpdateProductCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        return Ok(result);
    }

    [Authorize(Roles = "Seller")]
    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete(DeleteProductCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("SearchProducts")]
    public async Task<IActionResult> SearchProducts([FromQuery] GetAllProductsQuery request,CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        return Ok(result);
    }
}