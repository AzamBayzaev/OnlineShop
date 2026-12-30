using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.JwtToken.Commands;

namespace OnlineShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TokenController(IMediator mediator) : ControllerBase
{
    [HttpPost("refresh")]
    public async Task<ActionResult<string>> Refreshtoken(RefreshTokenCommand request, CancellationToken ct)
    {
        var result =  await mediator.Send(request, ct);
        return Ok(result);
    } 
}