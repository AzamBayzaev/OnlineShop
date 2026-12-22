using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.User.Commands;
using OnlineShop.Application.User.Dtos;
using OnlineShop.Application.User.Queries;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(IMediator mediator) : ControllerBase
{
    
    [HttpPost("Register")]
    public async Task<IActionResult> Register(RegisterUserCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request,ct);
        
        if(result is null)
            return BadRequest("Registration failed");
        
        return Ok(result);
    }

    [HttpPost("Verify")]
    public async Task<IActionResult> Verify(VerifyEmailCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        if(string.IsNullOrWhiteSpace(result))
            return BadRequest("Verification failed");
        
        return Ok(result);
    }

    [HttpPost("ResetVerifyEmail")]
    public async Task<IActionResult> ResetVerifyEmail(ResetVerifyEmailCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        if(string.IsNullOrWhiteSpace(result))
            return BadRequest("Reset verify email failed");
        
        return Ok(result);
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete(SoftDeleteUserCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        if(string.IsNullOrWhiteSpace(result))
            return BadRequest("Deletion failed");
        
        return Ok(result);
    }

    [HttpPatch("ChangeUserName")]
    public async Task<IActionResult> ChangeUserName(ChangeUserNameCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request,ct);
        
        return Ok(result);
    }

    [HttpPatch("ChangeUserRole")]
    public async Task<IActionResult> ChangeUserRole(ChangeRoleUserCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request,ct);
        
        if(string.IsNullOrWhiteSpace(result))
            return BadRequest("Change role failed");
        
        return Ok(result);
    }

    [HttpPost("ChangeEmail")]
    public async Task<IActionResult> ChangeEmail(ChangeEmailUserCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request,ct);
        
        if(string.IsNullOrWhiteSpace(result))
            return BadRequest("Change email failed");
        
        return Ok(result);
    }

    [HttpPatch("ConfirmChangeEmail")]
    public async Task<IActionResult> ConfirmChangeEmail(ConfirmChangeEmailUserCommand request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        if(string.IsNullOrWhiteSpace(result))
            return BadRequest("Confirm change email failed");
        
        return Ok(result);
    }
    
    [HttpGet("GetAllUsers")]
    public async Task<ActionResult<List<UserDto>>> GetAllUsers([FromQuery] GetAllUsersQuery request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        return Ok(result);
    }

    [HttpGet("GetUserById/{id}")] 
    public async Task<ActionResult<UserDto>> GetUserById([FromQuery] GetByIdUserQuery request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        if (result == null)
            return NotFound("User not found"); 
        
        return Ok(result);
    }

    [HttpGet("GetUserByName")]
    public async Task<ActionResult<UserDto>> GetUserByEmail([FromQuery] GetUserByName request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        if (result == null)
            return NotFound("User not found by email");
        
        return Ok(result);
    }

    [HttpGet("GetUserByRole")]
    public async Task<ActionResult<List<UserDto>>> GetUserByRole([FromQuery] GetUsersByRole request, CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        return Ok(result);
    }

    [HttpGet("GetUserProducts")]
    public async Task<ActionResult<List<Product>>> GetUserProducts([FromQuery] GetUserProductsQuery request,
        CancellationToken ct)
    {
        var result = await mediator.Send(request, ct);
        
        return Ok(result);
    }
}