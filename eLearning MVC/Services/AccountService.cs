using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Helpers.Files;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace eLearning_MVC.Services;

public class AccountService : IAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ImageUploadHelper _images;

    public AccountService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        ImageUploadHelper images)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _images = images;
    }

    public async Task<bool> LoginAsync(LoginViewModel model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user == null)
            return false;

        var result = await _signInManager.PasswordSignInAsync(
            user, model.Password, isPersistent: model.RememberMe, lockoutOnFailure: true);

        return result.Succeeded;
    }

    public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
    {
        var roleName = nameof(UserRole.User);

        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (!roleResult.Succeeded)
                return roleResult;
        }

        if (model.Photo is not { Length: > 0 })
            return IdentityResult.Failed(new IdentityError { Code = "Photo", Description = "Choose a profile photo." });

        try
        {
            _images.Validate(model.Photo);
        }
        catch (InvalidDataException error)
        {
            return IdentityResult.Failed(new IdentityError { Code = "Photo", Description = error.Message });
        }

        var email = model.Email.Trim();
        var user = new ApplicationUser
        {
            PhotoUrl = await _images.SaveAsync(model.Photo, "profiles"),
            FullName = model.FullName.Trim(),
            Email = email,
            UserName = email
        };

        IdentityResult result;
        try
        {
            result = await _userManager.CreateAsync(user, model.Password);
        }
        catch
        {
            _images.DeleteSafely(user.PhotoUrl);
            throw;
        }

        if (!result.Succeeded)
        {
            _images.DeleteSafely(user.PhotoUrl);
            return result;
        }

        var addRoleResult = await _userManager.AddToRoleAsync(user, roleName);
        if (!addRoleResult.Succeeded)
        {
            var deleteResult = await _userManager.DeleteAsync(user);
            if (deleteResult.Succeeded)
            {
                _images.DeleteSafely(user.PhotoUrl);
                return addRoleResult;
            }

            return IdentityResult.Failed(addRoleResult.Errors.Append(new IdentityError
            {
                Code = "RoleAssignmentFailed",
                Description = "The account was created, but its role could not be assigned. Contact the administrator."
            }).ToArray());
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return IdentityResult.Success;
    }

    public Task LogoutAsync() => _signInManager.SignOutAsync();
}
