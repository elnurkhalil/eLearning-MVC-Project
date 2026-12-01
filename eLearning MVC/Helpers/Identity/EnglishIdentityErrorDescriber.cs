using Microsoft.AspNetCore.Identity;
namespace eLearning_MVC.Helpers.Identity;
public sealed class EnglishIdentityErrorDescriber : IdentityErrorDescriber
{
    private static IdentityError Error(string code, string message) => new() { Code = code, Description = message };
    public override IdentityError DuplicateEmail(string email) => Error(nameof(DuplicateEmail), "An account with this email already exists. Sign in instead.");
    public override IdentityError DuplicateUserName(string userName) => Error(nameof(DuplicateUserName), "An account with this email already exists. Sign in instead.");
    public override IdentityError InvalidEmail(string? email) => Error(nameof(InvalidEmail), "Enter a valid email address.");
    public override IdentityError InvalidUserName(string? userName) => Error(nameof(InvalidUserName), "The email address contains invalid characters.");
    public override IdentityError PasswordTooShort(int length) => Error(nameof(PasswordTooShort), $"Your password must be at least {length} characters long.");
    public override IdentityError PasswordRequiresLower() => Error(nameof(PasswordRequiresLower), "Your password must include a lowercase letter.");
    public override IdentityError PasswordRequiresUpper() => Error(nameof(PasswordRequiresUpper), "Your password must include an uppercase letter.");
    public override IdentityError PasswordRequiresDigit() => Error(nameof(PasswordRequiresDigit), "Your password must include a number.");
    public override IdentityError PasswordRequiresNonAlphanumeric() => Error(nameof(PasswordRequiresNonAlphanumeric), "Your password must include a special character.");
    public override IdentityError DefaultError() => Error(nameof(DefaultError), "The operation could not be completed. Please try again.");
}
