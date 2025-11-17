namespace FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;

using FluentValidation;
using System.Linq;

internal sealed class RegisterUserCommandValidator: AbstractValidator<RegisterUserCommand>
{
    private const string SPECIAL_CHARACTERS = "!@#$%^&*()_+-=[]{}|;:',./<>?~";

    public RegisterUserCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Password)
            .NotEmpty()
            .MinimumLength(12)
            .MaximumLength(100)
            .Must(ContainsUppercase).WithMessage("Password must contain at least one uppercase letter.")
            .Must(ContainsLowercase).WithMessage("Password must contain at least one lowercase letter.")
            .Must(ContainsDigit).WithMessage("Password must contain at least one digit.")
            .Must(ContainsSpecialCharacter).WithMessage("Password must contain at least one special character.");
    }

    private static bool ContainsUppercase(string password) =>
        !string.IsNullOrWhiteSpace(password) && password.Any(char.IsUpper);

    private static bool ContainsLowercase(string password) =>
        !string.IsNullOrWhiteSpace(password) && password.Any(char.IsLower);

    private static bool ContainsDigit(string password) =>
        !string.IsNullOrWhiteSpace(password) && password.Any(char.IsDigit);

    private static bool ContainsSpecialCharacter(string password) =>
        !string.IsNullOrWhiteSpace(password) && password.Any(c => SPECIAL_CHARACTERS.Contains(c));
}