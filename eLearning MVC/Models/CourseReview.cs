namespace eLearning_MVC.Models;
public class CourseReview : BaseEntity
{
    public bool IsApproved { get; set; }
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    [Microsoft.EntityFrameworkCore.Precision(3, 2)]
    public decimal Stars { get; set; }
    public string Message { get; set; } = string.Empty;
}
