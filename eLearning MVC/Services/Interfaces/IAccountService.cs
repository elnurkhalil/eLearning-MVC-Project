using eLearning_MVC.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace eLearning_MVC.Services.Interfaces;

public interface IAccountService
{
    Task<bool> LoginAsync(LoginViewModel model);
    Task<IdentityResult> RegisterAsync(RegisterViewModel model);
    Task LogoutAsync();
}
