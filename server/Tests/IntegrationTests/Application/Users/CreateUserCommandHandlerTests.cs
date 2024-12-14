using Application.Users;
using Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Shared.Dtos.Users;
using Tests.Mocks;

public class CreateUserCommandHandlerTests
    : BaseCommandHandlerTests<CreateUserCommandHandler, CreateUserCommand, User>
{
    private readonly Mock<IPasswordHasher<User>> _passwordHasherMock;

    public CreateUserCommandHandlerTests()
        : base((db, mapper) =>
               {
                   var passwordHasherMock = PasswordHasherMock<User>.Create(
                       "password123", "hashed_password");
                   return new CreateUserCommandHandler(
                       db, mapper, passwordHasherMock.Object);
               })
    {
        _passwordHasherMock =
            PasswordHasherMock<User>.Create("password123", "hashed_password");
    }
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenValidDataProvided()
    {
        var userDto = new UserDto { Email = "test@example.com",
                                    Password = "password123" };
        var command = PrepareCommand(userDto);
        var result = await Handler.Handle(command, CancellationToken.None);
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        var returnedId = (int)okResult!.Value!;
        returnedId.Should().BeGreaterThan(0);
    }
}
