using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace eLearning_MVC.Models;

public class HomeSlide : BaseEntity
{

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Subtitle { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? ButtonText { get; set; } = string.Empty;

    [StringLength(300)]
    public string? ButtonUrl { get; set; } = string.Empty;

    [StringLength(100)]
    public string? SecondaryButtonText { get; set; }

    [StringLength(300)]
    public string? SecondaryButtonUrl { get; set; }

    [StringLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    [NotMapped]
    public IFormFile? ImageFile { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }
}
