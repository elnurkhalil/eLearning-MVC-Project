using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;

namespace eLearning_MVC.Services.Interfaces;

public interface ICategoryService
{
    Task<List<CourseCategory>> GetAllAsync();
    Task<List<CourseCategory>> GetVisibleAsync();
    Task<CourseCategory?> GetByIdAsync(int id);
    Task CreateAsync(CourseCategory model);
    Task<bool> UpdateAsync(CourseCategory model);
    Task<DeleteResult> DeleteAsync(int id);
}
