using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace eLearning_MVC.Models;

public class AboutSection : BaseEntity
{
    public List<AboutHighlight> Highlights { get; set; } = new();

    [StringLength(150)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Subtitle { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(3000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(3000)]
    public string? SecondDescription { get; set; }

    [StringLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    [NotMapped]
    public IFormFile? ImageFile { get; set; }

    [StringLength(100)]
    public string ButtonText { get; set; } = string.Empty;

    [StringLength(300)]
    public string ButtonUrl { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
