using Application.Users;

namespace Tests.Integration.Users;

public class DeleteUserCommandHandlerTests
    : BaseCommandHandlerTests<DeleteUserCommandHandler, DeleteUserCommand, User>
{
    public DeleteUserCommandHandlerTests()
        : base((db, mapper) => new DeleteUserCommandHandler(db))
    {
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccessAndRemoveUser_WhenUserExists()
    {
        var user = AddToDb(new User { Id = 1, Email = "test@example.com",
                                      HashedPassword = "hashed_password" });

        var result = await Handler.Handle(new DeleteUserCommand(user.Id),
                                          CancellationToken.None);

        result.Should().BeOfType<OkResult>();
        DbContext.Users.FirstOrDefault(u => u.Id == user.Id).Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        var command = new DeleteUserCommand(999);

        var result = await Handler.Handle(command, CancellationToken.None);
        result.Should().BeOfType<NotFoundResult>();
    }
}
