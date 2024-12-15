using Shared.Dtos.Users;

namespace Tests.Integration.Users;

public class CreateUserDtoValidatorTests
{
    private readonly UserDtoValidator _validator;

    public CreateUserDtoValidatorTests()
    {
        var dbValidatorMock = DbValidatorMock.Create(emailExists: false);
        _validator = new UserDtoValidator(dbValidatorMock.Object);
    }

    [Theory]
    [InlineData("", "password123")]
    [InlineData("valid@test.com", "")]
    [InlineData("invalid-email", "password123")]
    [InlineData("valid@test.com", "123")]
    public async Task Should_HaveValidationError_When_InputIsInvalid(
        string email, string password)
    {
        var userDto = new CreateUserDto { Email = email, Password = password };
        var result = await _validator.TestValidateAsync(userDto);
        result.IsValid.Should().BeFalse(
            "Invalid input should fail validation.");
    }

    [Fact]
    public async Task Should_NotHaveValidationErrors_When_InputIsValid()
    {
        var CreateUserDto =
            new CreateUserDto { Email = "valid@test.com",
                                Password = "StrongPassword123" };
        var result = await _validator.TestValidateAsync(CreateUserDto);
        result.IsValid.Should().BeTrue("Valid input should pass validation.");
    }
}
