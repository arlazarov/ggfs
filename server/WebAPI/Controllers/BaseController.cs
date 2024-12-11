using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Models;

namespace WebAPI.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    private ISender? _mediator = null;
    protected ISender Mediator => _mediator ??=
        HttpContext.RequestServices.GetRequiredService<ISender>();

    protected async Task<IActionResult> BasicAction<TCommand, TResponse>(
            TCommand command)
        where TCommand : IRequest<RequestResponse<TResponse>>
    {
        var response = await Mediator.Send(command);

        return response.Success
            ? Ok(new { response = response.Response })
            : BadRequest(new { errors = response.Errors });
    }
}

