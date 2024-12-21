using Microsoft.AspNetCore.Identity;
using Shared.Dtos.Users;

namespace Application.Users;

public record CreateUserCommand(CreateUserDto Dto) : IRequest<IActionResult>;

public class CreateUserCommandHandler(IAppDbContext dbContext, IMapper mapper,
                                      IPasswordHasher<User> passwordHasher)
    : BaseCommandHandler<CreateUserCommand>(dbContext, mapper)
{
    private readonly IPasswordHasher<User> _passwordHasher = passwordHasher;

    public override async Task<IActionResult> Handle(
        CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = Map<User>(request.Dto);
        user.HashedPassword =
            _passwordHasher.HashPassword(user, request.Dto.Password);

        await DbContext.Users.AddAsync(user, cancellationToken);
        await DbContext.SaveChangesAsync(cancellationToken);

        return Ok(user.Id);
    }
}
