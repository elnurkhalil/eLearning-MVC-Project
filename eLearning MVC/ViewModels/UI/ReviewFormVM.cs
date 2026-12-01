using System.ComponentModel.DataAnnotations;
namespace eLearning_MVC.ViewModels;
public class ReviewFormVM
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a valid course.")]
    public int CourseId { get; set; }
    [Range(typeof(decimal), "1", "5", ErrorMessage = "Choose between 1 and 5 stars.")]
    public decimal Stars { get; set; }
    [Required(ErrorMessage = "Tell us about your learning experience.")]
    [StringLength(1000, ErrorMessage = "Your review must be 1000 characters or fewer.")]
    public string Message { get; set; } = string.Empty;
}
