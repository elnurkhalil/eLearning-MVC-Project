using System.ComponentModel.DataAnnotations;

namespace eLearning_MVC.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Choose a profile photo.")]
    public IFormFile? Photo { get; set; }
    [Required(ErrorMessage = "Enter your first and last name.")]
    [StringLength(120, ErrorMessage = "Your name cannot exceed 120 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your password.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Your password must be between 6 and 100 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm your password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}