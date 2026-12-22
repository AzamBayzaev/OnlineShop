using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.UserAddress.Commands;

namespace OnlineShop.Controllers;

[ApiController]
[Route("api/useraddress")]
public class UserAddressController(IMediator mediator) : ControllerBase
{
    [HttpPost("Create")]
    public async Task<IActionResult> Create(CreateUserAddressCommand request, CancellationToken ct)
    {
        var result = await  mediator.Send(request, ct);
        return Ok(result);
    }

    [HttpPatch("Update")]
    public async Task<IActionResult> Update(UpdateUserAddressCommand request, CancellationToken ct)
    {
        var result = await  mediator.Send(request, ct);
        return Ok(result);
    }
}