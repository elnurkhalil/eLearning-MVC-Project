using System.ComponentModel.DataAnnotations;

namespace eLearning_MVC.ViewModels.Admin.Contact;

public class FooterContactViewModel
{
    [Required, StringLength(200)]
    public string Address { get; set; } = "123 Street, New York, USA";

    [Required, Phone, StringLength(50)]
    public string Phone { get; set; } = "+012 345 67890";

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = "info@example.com";

    [Url, StringLength(200)]
    [RegularExpression(@"https?://.+", ErrorMessage = "Enter an HTTP or HTTPS address.")]
    public string? Twitter { get; set; }

    [Url, StringLength(200)]
    [RegularExpression(@"https?://.+", ErrorMessage = "Enter an HTTP or HTTPS address.")]
    public string? Facebook { get; set; }

    [Url, StringLength(200)]
    [RegularExpression(@"https?://.+", ErrorMessage = "Enter an HTTP or HTTPS address.")]
    public string? YouTube { get; set; }

    [Url, StringLength(200)]
    [RegularExpression(@"https?://.+", ErrorMessage = "Enter an HTTP or HTTPS address.")]
    public string? LinkedIn { get; set; }
}
