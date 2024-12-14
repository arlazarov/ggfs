using FluentValidation.TestHelper;
using Tests.Mocks;
using Shared.Dtos.Users;
using FluentAssertions;

public class UserDtoValidatorTests
{
    private readonly UserDtoValidator _validator;

    public UserDtoValidatorTests()
    {
        var dbValidatorMock = DbValidatorMock.Create(emailExists: false);
        _validator = new UserDtoValidator(dbValidatorMock.Object);
    }

    [Theory]
    [InlineData("", "password123")]              // Empty email
    [InlineData("valid@test.com", "")]           // Empty password
    [InlineData("invalid-email", "password123")] // Invalid email format
    [InlineData("valid@test.com", "123")]        // Short password
    public async Task Should_HaveValidationError_When_InputIsInvalid(
        string email, string password)
    {
        var userDto = new UserDto { Email = email, Password = password };
        var result = await _validator.TestValidateAsync(userDto);
        result.IsValid.Should().BeFalse(
            "Invalid input should fail validation.");
    }

    [Fact]
    public async Task Should_NotHaveValidationErrors_When_InputIsValid()
    {
        var userDto = new UserDto { Email = "valid@test.com",
                                    Password = "StrongPassword123" };
        var result = await _validator.TestValidateAsync(userDto);
        result.IsValid.Should().BeTrue("Valid input should pass validation.");
    }
}
