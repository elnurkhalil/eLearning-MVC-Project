using eLearning_MVC.ViewModels;

namespace eLearning_MVC.Services.Interfaces;

public interface IDashboardService
{
    Task<AdminDashboardViewModel> GetAsync();
    Task<AdminContentViewModel?> GetContentOverviewAsync(string section);
}
