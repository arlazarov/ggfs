using Shared.Dtos.Users;

public class UpdateUserDtoValidatorTests
{
    private readonly UpdateDtoValidator _validator;

    public UpdateUserDtoValidatorTests()
    {
        var dbValidatorMock = DbValidatorMock.Create(emailExists: false);
        _validator = new UpdateDtoValidator(dbValidatorMock.Object);
    }

    [Theory]
    [InlineData("valid@test.com", "123")]
    [InlineData("invalid-email", "")]
    public async Task Should_HaveValidationError_When_InputIsInvalid(
        string email, string password)
    {
        var updateUserDto =
            new UpdateUserDto { Email = email, Password = password };
        var result = await _validator.TestValidateAsync(updateUserDto);
        result.IsValid.Should().BeFalse(
            "Invalid input should fail validation.");
    }

    [Theory]
    [InlineData("valid@test.com", "123456")]
    [InlineData("valid@test.com", "")]
    public async Task Should_NotHaveValidationErrors_When_InputIsValid(
        string email, string password)
    {
        var updateUserDto =
            new UpdateUserDto { Email = email, Password = password };
        var result = await _validator.TestValidateAsync(updateUserDto);
        result.IsValid.Should().BeTrue("Valid input should pass validation.");
    }
}
