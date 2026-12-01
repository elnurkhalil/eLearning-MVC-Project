using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace eLearning_MVC.Models;

public class Testimonial : BaseEntity
{

    [Required]
    [StringLength(100)]
    public string ClientName { get; set; } = string.Empty;

    [StringLength(150)]
    public string Position { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Message { get; set; } = string.Empty;

    [StringLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    [NotMapped]
    public IFormFile? ImageFile { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
