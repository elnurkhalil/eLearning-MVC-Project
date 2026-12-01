using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;
using eLearning_MVC.ViewModels;

namespace eLearning_MVC.Services.Interfaces;

public interface ICourseService
{
    Task<List<Course>> GetAllAsync();
    Task<List<Course>> GetPopularAsync();
    Task<Course?> GetByIdAsync(int id);
    Task CreateAsync(Course model);
    Task<bool> UpdateAsync(Course model);
    Task<DeleteResult> DeleteAsync(int id);
    Task<Course?> GetDetailsAsync(int id);
    Task<CoursesPageViewModel> GetCatalogAsync(int? categoryId);
    Task<List<CourseCategory>> GetCategoriesAsync();
    Task<List<Instructor>> GetInstructorsAsync();
    Task<Dictionary<string, string>> ValidateRelationsAsync(Course course);
}
