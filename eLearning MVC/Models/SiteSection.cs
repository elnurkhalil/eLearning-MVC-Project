using System.ComponentModel.DataAnnotations;

namespace eLearning_MVC.Models;

public class SiteSection : BaseEntity
{

    [Required]
    [StringLength(50)]
    public string PageKey { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string SectionKey { get; set; } = string.Empty;

    [StringLength(200)]
    public string Heading { get; set; } = string.Empty;

    [StringLength(200)]
    public string Subheading { get; set; } = string.Empty;

    public bool IsVisible { get; set; } = true;

    public int SortOrder { get; set; }
}