using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Dtos.Users;

namespace Application.Users;

public record UpdateUserCommand(UpdateUserDto Dto) : IRequest<IActionResult>;

public class UpdateUserCommandHandler(IAppDbContext dbContext, IMapper mapper,
                                      IPasswordHasher<User> passwordHasher)
    : BaseCommandHandler<UpdateUserCommand>(dbContext, mapper)
{
    private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;

    public override async Task<IActionResult> Handle(
        UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await DbContext.Users.FirstOrDefaultAsync(
            x => x.Id == request.Dto.Id, cancellationToken: cancellationToken);
        if (user is null)
            return new NotFoundResult();

        if (!string.IsNullOrWhiteSpace(request.Dto.Password))
            user.HashedPassword =
                _passwordHasher.HashPassword(user, request.Dto.Password);

        Mapper.Map(request.Dto, user);

        await DbContext.SaveChangesAsync(cancellationToken);

        return Ok();
    }
}
