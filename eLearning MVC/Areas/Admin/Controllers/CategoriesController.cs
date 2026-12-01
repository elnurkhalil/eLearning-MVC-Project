using eLearning_MVC.ViewModels.Admin.Categories;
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
public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly ImageUploadHelper _images;

    public CategoriesController(ICategoryService categoryService, ImageUploadHelper images)
    {
        _categoryService = categoryService;
        _images = images;
    }

    public async Task<IActionResult> Index()
    {
        SetPageInfo("Categories");
        var categories = await _categoryService.GetAllAsync();
        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        SetPageInfo("New Category");
        return View("Form", new CourseCategory());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseCategoryFormVM input)
    {
        var category = input.ToEntity();
        if (category.ImageFile is not { Length: > 0 })
            ModelState.AddModelError("ImageFile", "Choose an image.");
        ValidateImage(category.ImageFile);
        if (!ModelState.IsValid)
        {
            SetPageInfo("New Category");
            return View("Form", category);
        }

        await _categoryService.CreateAsync(category);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
            return NotFound();
        SetPageInfo("Edit Category");
        return View("Form", category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseCategoryFormVM input)
    {
        var model = input.ToEntity();
        if (id != model.Id)
            return BadRequest();
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
            return NotFound();
        ValidateImage(model.ImageFile);
        if (!ModelState.IsValid)
        {
            model.ImageUrl = category.ImageUrl;
            SetPageInfo("Edit Category");
            return View("Form", model);
        }

        if (!await _categoryService.UpdateAsync(model))
            return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteAsync(id);
        if (result == DeleteResult.HasRelatedCourses)
            TempData["ErrorMessage"] = "This category cannot be deleted while courses are assigned to it.";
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
            ModelState.AddModelError(nameof(CourseCategory.ImageFile), ex.Message);
        }
    }

    private void SetPageInfo(string title)
    {
        ViewData["AdminSection"] = "categories";
        ViewData["Title"] = title;
    }
}
