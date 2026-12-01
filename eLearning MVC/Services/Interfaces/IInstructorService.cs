using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;

namespace eLearning_MVC.Services.Interfaces;

public interface IInstructorService
{
    Task<List<Instructor>> GetAllAsync();
    Task<List<Instructor>> GetVisibleAsync();
    Task<Instructor?> GetByIdAsync(int id);
    Task CreateAsync(Instructor model);
    Task<bool> UpdateAsync(Instructor model);
    Task<DeleteResult> DeleteAsync(int id);
}
