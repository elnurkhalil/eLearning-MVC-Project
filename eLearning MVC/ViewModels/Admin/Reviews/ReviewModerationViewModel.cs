using eLearning_MVC.Models;

namespace eLearning_MVC.ViewModels.Admin.Reviews;

public class ReviewModerationViewModel
{
    public List<CourseReview> Reviews { get; set; } = new();
    public int PendingCount { get; set; }
    public int ApprovedCount { get; set; }
}
