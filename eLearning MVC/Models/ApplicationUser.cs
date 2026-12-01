using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace eLearning_MVC.Models;

public class ApplicationUser : IdentityUser
{
    public string? PhotoUrl { get; set; }
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;
}