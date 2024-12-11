using Application.Users;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos.Users;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
public class UsersController : BaseController
{
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserDto dto)
        => await BasicAction<CreateUserCommand, int>(new CreateUserCommand(dto));
}
