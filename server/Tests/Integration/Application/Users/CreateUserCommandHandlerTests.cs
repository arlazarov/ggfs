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
    public async Task Handle_ShouldReturnSuccess_WhenValidDataProvided()
    {
        _passwordHasherMock
            .Setup(hasher =>
                       hasher.HashPassword(It.IsAny<User>(), "password123"))
            .Returns("hashed_password");

        var createUserDto = new CreateUserDto { Email = "test@example.com",
                                                Password = "password123" };

        var command = PrepareCommand(createUserDto);

        var result = await Handler.Handle(command, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        var returnedId = (int)okResult!.Value!;
        returnedId.Should().BeGreaterThan(0);
    }
}
