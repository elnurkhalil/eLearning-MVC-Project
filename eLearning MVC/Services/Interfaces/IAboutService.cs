using eLearning_MVC.Models;

namespace eLearning_MVC.Services.Interfaces;

public interface IAboutService
{
    Task<AboutSection?> GetAsync();
    Task<AboutSection?> GetByIdAsync(int id);
    Task<AboutSection?> GetVisibleAsync();
    Task<bool> SaveAsync(AboutSection model);
    Task HideAsync();
}
