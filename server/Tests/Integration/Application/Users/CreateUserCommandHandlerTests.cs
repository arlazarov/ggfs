using Application.Users;
using Microsoft.AspNetCore.Identity;
using Shared.Dtos.Users;

namespace Tests.Integration.Users;

public class CreateUserCommandHandlerTests
    : BaseCommandHandlerTests<CreateUserCommandHandler, CreateUserCommand, User>
{
    private readonly Mock<IPasswordHasher<User>> _passwordHasherMock;

    public CreateUserCommandHandlerTests()
        : base((db, mapper) =>
               {
                   var passwordHasherMock = new Mock<IPasswordHasher<User>>();
                   return new CreateUserCommandHandler(
                       db, mapper, passwordHasherMock.Object);
               })
    {
        _passwordHasherMock = new Mock<IPasswordHasher<User>>();
        Handler = new CreateUserCommandHandler(DbContext, Mapper,
                                               _passwordHasherMock.Object);
    }

    [Fact]
    public async Task
    Handle_ShouldReturnSuccessAndAddUserToDatabase_WhenValidDataProvided()
    {
        _passwordHasherMock
            .Setup(h => h.HashPassword(It.IsAny<User>(), "password123"))
            .Returns("hashed_password");

        var command = new CreateUserCommand(
            new CreateUserDto { Email = "test@example.com",
                                Password = "password123" });

        var result = await Handler.Handle(command, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
        var returnedId = ((OkObjectResult)result).Value as int ? ;
        returnedId.Should().NotBeNull().And.BeGreaterThan(0);

        var createdUser =
            DbContext.Users.FirstOrDefault(u => u.Email == "test@example.com");
        createdUser.Should().NotBeNull();
        createdUser!.Email.Should().Be("test@example.com");
        createdUser.HashedPassword.Should().Be("hashed_password");
    }
}
