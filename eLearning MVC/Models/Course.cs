using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace eLearning_MVC.Models;

public class Course : BaseEntity
{
    public List<CourseReview> Reviews { get; set; } = new();

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    [StringLength(100)]
    public string ReadMoreButtonText { get; set; } = "Read More";

    [StringLength(100)]
    public string JoinNowButtonText { get; set; } = "Join Now";

    [StringLength(3000)]
    public string Description { get; set; } = string.Empty;

    [StringLength(300)]
    public string ImageUrl { get; set; } = string.Empty;

    [NotMapped]
    public IFormFile? ImageFile { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [StringLength(30)]
    public string Duration { get; set; } = string.Empty;

    public int StudentCount { get; set; }

    [Range(0, 5)]
    public double Rating { get; set; } = 5;

    public int CategoryId { get; set; }
    public CourseCategory? Category { get; set; }

    public int? InstructorId { get; set; }
    public Instructor? Instructor { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
