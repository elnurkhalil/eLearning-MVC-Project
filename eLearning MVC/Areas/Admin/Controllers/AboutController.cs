using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.Helpers.Files;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearning_MVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class AboutController : Controller
{
    private readonly IAboutService _aboutService;
    private readonly ImageUploadHelper _images;

    public AboutController(IAboutService aboutService, ImageUploadHelper images)
    {
        _aboutService = aboutService;
        _images = images;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        SetPageInfo();
        var about = await _aboutService.GetAsync();
        return View(about ?? new AboutSection());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind("Id,Subtitle,Title,Description,SecondDescription,ImageFile,IsActive")] AboutSection about, string? highlightLines)
    {
        var existing = about.Id == 0 ? null : await _aboutService.GetByIdAsync(about.Id);
        if (about.Id != 0 && existing == null)
            return NotFound();
        if (string.IsNullOrWhiteSpace(existing?.ImageUrl) && about.ImageFile is not { Length: > 0 })
            ModelState.AddModelError(nameof(AboutSection.ImageFile), "Choose an image.");
        about.Highlights = (highlightLines ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select((text, index) => new AboutHighlight { Text = text, SortOrder = index }).ToList();
        if (about.Highlights.Any(h => h.Text.Length > 200))
            ModelState.AddModelError("highlightLines", "Each highlight can contain up to 200 characters.");
        ValidateImage(about.ImageFile);
        if (!ModelState.IsValid)
        {
            if (existing != null) about.ImageUrl = existing.ImageUrl;
            SetPageInfo();
            return View(about);
        }

        if (!await _aboutService.SaveAsync(about))
            return NotFound();
        TempData["SuccessMessage"] = "The About Us section has been saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Hide()
    {
        await _aboutService.HideAsync();
        TempData["SuccessMessage"] = "The About Us section has been removed from the website.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidateImage(IFormFile? file)
    {
        try
        {
            _images.Validate(file);
        }
        catch (InvalidDataException ex)
        {
            ModelState.AddModelError(nameof(AboutSection.ImageFile), ex.Message);
        }
    }

    private void SetPageInfo()
    {
        ViewData["AdminSection"] = "about";
        ViewData["Title"] = "About Us";
    }
}
