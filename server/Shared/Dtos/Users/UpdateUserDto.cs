using FluentValidation;
using Shared.Interfaces;
using Shared.Models;

namespace Shared.Dtos.Users;

public class UpdateUserDto : IDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UpdateDtoValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateDtoValidator(IDbValidator dbValidator)
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email must be a valid email address.")
            .MustAsync(async (dto, email, ct) =>
                           !(await dbValidator.IsEmailExists(
                               email, dto.Id, CancellationToken.None)))
            .WithMessage("Email already in use.");

        RuleFor(x => x.Password)
            .MinimumLength(6)
            .WithMessage("Password must be at least 6 characters long.")
            .When(x => !string.IsNullOrEmpty(x.Password));
    }
}
