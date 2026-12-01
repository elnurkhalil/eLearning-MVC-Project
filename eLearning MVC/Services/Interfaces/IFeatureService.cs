using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;

namespace eLearning_MVC.Services.Interfaces;

public interface IFeatureService
{
    Task<List<HomeFeature>> GetAllAsync();
    Task<List<HomeFeature>> GetVisibleAsync();
    Task<HomeFeature?> GetByIdAsync(int id);
    Task CreateAsync(HomeFeature model);
    Task<bool> UpdateAsync(HomeFeature model);
    Task<DeleteResult> DeleteAsync(int id);
}
