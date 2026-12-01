using eLearning_MVC.ViewModels.Admin.Slides;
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
public class SlidesController : Controller
{
    private readonly ISliderService _sliderService;
    private readonly ImageUploadHelper _images;

    public SlidesController(ISliderService sliderService, ImageUploadHelper images)
    {
        _sliderService = sliderService;
        _images = images;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["AdminSection"] = "slides";
        ViewData["Title"] = "Homepage Slides";
        var slides = await _sliderService.GetAllAsync();
        return View(slides);
    }

    [HttpGet]
    public IActionResult Create()
    {
        SetFormInfo("Create", "Add Slide");
        return View("Form", new HomeSlide
        {
            IsActive = true,
            ButtonText = "Read More",
            ButtonUrl = "/Courses",
            SecondaryButtonText = "Join Now",
            SecondaryButtonUrl = "/Account/Register"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HomeSlideFormVM input)
    {
        var model = input.ToEntity();
        if (model.ImageFile is not { Length: > 0 })
            ModelState.AddModelError("ImageFile", "Choose an image.");
        ValidateImage(model.ImageFile);
        if (!ModelState.IsValid)
        {
            SetFormInfo("Create", "Add Slide");
            return View("Form", model);
        }

        await _sliderService.CreateAsync(model);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var slide = await _sliderService.GetByIdAsync(id);
        if (slide == null)
            return NotFound();
        SetFormInfo("Edit", "Edit Slide");
        return View("Form", slide);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HomeSlideFormVM input)
    {
        var model = input.ToEntity();
        if (id != model.Id)
            return BadRequest();
        var slide = await _sliderService.GetByIdAsync(id);
        if (slide == null)
            return NotFound();
        ValidateImage(model.ImageFile);
        if (!ModelState.IsValid)
        {
            model.ImageUrl = slide.ImageUrl;
            SetFormInfo("Edit", "Edit Slide");
            return View("Form", model);
        }

        if (!await _sliderService.UpdateAsync(model))
            return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _sliderService.DeleteAsync(id);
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
            ModelState.AddModelError(nameof(HomeSlide.ImageFile), ex.Message);
        }
    }

    private void SetFormInfo(string action, string title)
    {
        ViewData["FormAction"] = action;
        ViewData["Title"] = title;
        ViewData["AdminSection"] = "slides";
    }
}
