using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using eLearning_MVC.Models;
namespace eLearning_MVC.ViewModels.Admin.Slides;
public class HomeSlideFormVM
{
    [StringLength(1000)]
    public string? Description { get; set; }

    public int Id { get; set; }

    public IFormFile? ImageFile { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }

    [StringLength(150)]
    public string? Subtitle { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    public HomeSlide ToEntity() => new()
    {
        Description = this.Description,
        Id = this.Id,
        ImageFile = this.ImageFile,
        IsActive = this.IsActive,
        SortOrder = this.SortOrder,
        Subtitle = this.Subtitle,
        Title = this.Title
    };
}
