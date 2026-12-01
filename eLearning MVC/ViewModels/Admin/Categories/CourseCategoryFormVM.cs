using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using eLearning_MVC.Models;
namespace eLearning_MVC.ViewModels.Admin.Categories;
public class CourseCategoryFormVM
{
    public int Id { get; set; }

    public IFormFile? ImageFile { get; set; }

    public bool IsActive { get; set; } = true;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public CourseCategory ToEntity() => new()
    {
        Id = this.Id,
        ImageFile = this.ImageFile,
        IsActive = this.IsActive,
        Name = this.Name,
        SortOrder = this.SortOrder
    };
}
