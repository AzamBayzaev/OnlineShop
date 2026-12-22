using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.UserBalance.Commands;
using OnlineShop.Application.UserBalance.Queries;

namespace OnlineShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserBalanceController(IMediator mediator) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateUserBalance([FromBody] DepositUserBalanceCommand request,CancellationToken ct)
    {
        var result = await mediator.Send(request,ct);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("GetUserBalance")]
    public async Task<IActionResult> GetUserBalance([FromQuery] GetUserBalanceByUserNameQuery request, CancellationToken ct)
    {
        var result = await mediator.Send(request,ct);
        return Ok(result);
    }
    
}