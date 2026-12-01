using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;

namespace eLearning_MVC.Services.Interfaces;

public interface ISliderService
{
    Task<List<HomeSlide>> GetAllAsync();
    Task<List<HomeSlide>> GetVisibleAsync();
    Task<HomeSlide?> GetByIdAsync(int id);
    Task CreateAsync(HomeSlide model);
    Task<bool> UpdateAsync(HomeSlide model);
    Task<DeleteResult> DeleteAsync(int id);
}
