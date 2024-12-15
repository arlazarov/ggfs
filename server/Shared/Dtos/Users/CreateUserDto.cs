using FluentValidation;
using Shared.Interfaces;
using Shared.Models;

namespace Shared.Dtos.Users;

public class CreateUserDto : IDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UserDtoValidator : AbstractValidator<CreateUserDto>
{
    public UserDtoValidator(IDbValidator dbValidator)
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email must be a valid email address.")
            .MustAsync(async (dto, email, ct) =>
                           !(await dbValidator.IsEmailExists(
                               email, null, CancellationToken.None)))
            .WithMessage("Email already in use.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.")
            .MinimumLength(6)
            .WithMessage("Password must be at least 6 characters long.");
    }
}
