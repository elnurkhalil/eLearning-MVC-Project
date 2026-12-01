using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;
using eLearning_MVC.ViewModels;
using eLearning_MVC.ViewModels.Admin.Reviews;

namespace eLearning_MVC.Services.Interfaces;

public interface IReviewService
{
    Task<List<Testimonial>> GetTestimonialsAsync();
    Task<ReviewModerationViewModel> GetModerationAsync(string status);
    Task<ReviewSaveResult> SaveAsync(ReviewFormVM input, string userId);
    Task<bool> ApproveAsync(int id);
    Task<bool> HideAsync(int id);
    Task<bool> DeleteAsync(int id);
}
