using Application.Users;
using Microsoft.AspNetCore.Identity;
using Shared.Dtos.Users;

namespace Tests.Integration.Users;

public class UpdateUserCommandHandlerTests
    : BaseCommandHandlerTests<UpdateUserCommandHandler, UpdateUserCommand, User>
{
    private readonly Mock<IPasswordHasher<User>> _passwordHasherMock;

    public UpdateUserCommandHandlerTests()
        : base((db, mapper) =>
               {
                   var passwordHasherMock = new Mock<IPasswordHasher<User>>();
                   return new UpdateUserCommandHandler(
                       db, mapper, passwordHasherMock.Object);
               })
    {
        _passwordHasherMock = new Mock<IPasswordHasher<User>>();
        Handler = new UpdateUserCommandHandler(DbContext, Mapper,
                                               _passwordHasherMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        var command = PrepareCommand(
            new UpdateUserDto { Id = 999, Email = "notfound@test.com" });

        (await Handler.Handle(command, CancellationToken.None))
            .Should()
            .BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Handle_ShouldUpdatePassword_WhenPasswordProvided()
    {
        var user = AddToDb(new User { Id = 1, Email = "test@example.com",
                                      HashedPassword = "old_hash" });

        _passwordHasherMock.Setup(h => h.HashPassword(user, "new_password"))
            .Returns("new_hash");

        var command = PrepareCommand(
            new UpdateUserDto { Id = 1, Email = "new@example.com",
                                Password = "new_password" });

        (await Handler.Handle(command, CancellationToken.None))
            .Should()
            .BeOfType<OkResult>();

        DbContext.Users.First(u => u.Id == 1)
            .Should()
            .BeEquivalentTo(new { Id = 1, Email = "new@example.com",
                                  HashedPassword = "new_hash" });

        _passwordHasherMock.Verify(h => h.HashPassword(user, "new_password"),
                                   Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldNotUpdatePassword_WhenPasswordNotProvided()
    {
        var user = AddToDb(new User { Id = 1, Email = "test@example.com",
                                      HashedPassword = "old_hash" });

        var command = PrepareCommand(
            new UpdateUserDto { Id = 1, Email = "new@example.com",
                                Password = "" });

        (await Handler.Handle(command, CancellationToken.None))
            .Should()
            .BeOfType<OkResult>();

        DbContext.Users.First(u => u.Id == 1)
            .Should()
            .BeEquivalentTo(new { Id = 1, Email = "new@example.com",
                                  HashedPassword = "old_hash" });

        _passwordHasherMock.Verify(
            h => h.HashPassword(It.IsAny<User>(), It.IsAny<string>()),
            Times.Never);
    }
}
