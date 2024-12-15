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
        var updateUserDto =
            new UpdateUserDto { Id = 999, Email = "notfound@test.com" };
        var command = PrepareCommand(updateUserDto);
        var result = await Handler.Handle(command, CancellationToken.None);
        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Handle_ShouldUpdatePassword_WhenPasswordProvided()
    {
        var existingUser =
            AddToDb(new User { Id = 1, Email = "test@example.com",
                               HashedPassword = "hashed_password" });

        var updateUserDto = new UpdateUserDto { Id = existingUser.Id,
                                                Email = "updated@example.com",
                                                Password = "new_password123" };

        _passwordHasherMock
            .Setup(hasher =>
                       hasher.HashPassword(existingUser, "new_password123"))
            .Returns("hashed_new_password");

        var command = PrepareCommand(updateUserDto);

        var result = await Handler.Handle(command, CancellationToken.None);

        result.Should().BeOfType<OkResult>();
        var updatedUser = DbContext.Users.First(u => u.Id == existingUser.Id);
        updatedUser.Email.Should().Be("updated@example.com");
        updatedUser.HashedPassword.Should().Be("hashed_new_password");

        _passwordHasherMock.Verify(
            hasher => hasher.HashPassword(existingUser, "new_password123"),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldNotUpdatePassword_WhenPasswordNotProvided()
    {
        var existingUser =
            AddToDb(new User { Id = 1, Email = "test@example.com",
                               HashedPassword = "old_hashed_password" });

        var updateUserDto =
            new UpdateUserDto { Id = existingUser.Id,
                                Email = "updated@example.com", Password = "" };

        var command = PrepareCommand(updateUserDto);

        var result = await Handler.Handle(command, CancellationToken.None);

        result.Should().BeOfType<OkResult>();
        var updatedUser = DbContext.Users.First(u => u.Id == existingUser.Id);
        updatedUser.Email.Should().Be("updated@example.com");
        updatedUser.HashedPassword.Should().Be("old_hashed_password");

        _passwordHasherMock.Verify(
            hasher => hasher.HashPassword(It.IsAny<User>(), It.IsAny<string>()),
            Times.Never);
    }
}
