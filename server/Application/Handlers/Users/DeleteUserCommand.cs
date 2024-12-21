namespace Application.Users;

public record DeleteUserCommand(int UserId) : IRequest<IActionResult>;

public class DeleteUserCommandHandler(IAppDbContext dbContext)
    : IRequestHandler<DeleteUserCommand, IActionResult>
{
    private readonly IAppDbContext _dbContext = dbContext;

    public async Task<IActionResult> Handle(DeleteUserCommand request,
                                            CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.FindAsync([request.UserId],
                                                    cancellationToken);

        if (user == null)
            return new NotFoundResult();

        _dbContext.Users.Remove(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new OkResult();
    }
}
