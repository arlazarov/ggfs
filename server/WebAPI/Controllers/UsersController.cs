using Application.Users;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos.Users;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
public class UsersController : BaseController
{
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto) =>
        await Mediator.Send(new CreateUserCommand(dto));

    [HttpPut]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto dto) =>
        await Mediator.Send(new UpdateUserCommand(dto));

    [HttpDelete]
    public async Task<IActionResult> DeleteUser([FromBody] int UserId) =>
        await Mediator.Send(new DeleteUserCommand(UserId));
}
