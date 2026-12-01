using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using eLearning_MVC.Models;
namespace eLearning_MVC.ViewModels.Admin.Courses;
public class CourseFormVM
{
    public int CategoryId { get; set; }

    [StringLength(3000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(30)]
    public string Duration { get; set; } = string.Empty;

    public int Id { get; set; }

    public IFormFile? ImageFile { get; set; }

    public int? InstructorId { get; set; }

    public bool IsActive { get; set; } = true;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [StringLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public int StudentCount { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public Course ToEntity() => new()
    {
        CategoryId = this.CategoryId,
        Description = this.Description,
        Duration = this.Duration,
        Id = this.Id,
        ImageFile = this.ImageFile,
        InstructorId = this.InstructorId,
        IsActive = this.IsActive,
        Price = this.Price,
        ShortDescription = this.ShortDescription,
        SortOrder = this.SortOrder,
        StudentCount = this.StudentCount,
        Title = this.Title
    };
}
