using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eLearning_MVC.Models;

public class HomeFeature : BaseEntity
{

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [StringLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string IconCssClass { get; set; } = "fas fa-graduation-cap";

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}