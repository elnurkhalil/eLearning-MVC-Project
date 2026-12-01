using eLearning_MVC.ViewModels.Admin.Instructors;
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
public class InstructorsController : Controller
{
    private readonly IInstructorService _instructorService;
    private readonly ImageUploadHelper _images;

    public InstructorsController(IInstructorService instructorService, ImageUploadHelper images)
    {
        _instructorService = instructorService;
        _images = images;
    }

    public async Task<IActionResult> Index()
    {
        SetPageInfo("Instructors");
        return View(await _instructorService.GetAllAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        SetPageInfo("New Instructor");
        return View("Form", new Instructor());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InstructorFormVM input)
    {
        var instructor = input.ToEntity();
        if (instructor.ImageFile is not { Length: > 0 })
            ModelState.AddModelError("ImageFile", "Choose an image.");
        ValidateImage(instructor.ImageFile);
        if (!ModelState.IsValid)
        {
            SetPageInfo("New Instructor");
            return View("Form", instructor);
        }

        await _instructorService.CreateAsync(instructor);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var instructor = await _instructorService.GetByIdAsync(id);
        if (instructor == null)
            return NotFound();
        SetPageInfo("Edit Instructor");
        return View("Form", instructor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InstructorFormVM input)
    {
        var model = input.ToEntity();
        if (id != model.Id)
            return BadRequest();
        var instructor = await _instructorService.GetByIdAsync(id);
        if (instructor == null)
            return NotFound();
        ValidateImage(model.ImageFile);
        if (!ModelState.IsValid)
        {
            model.ImageUrl = instructor.ImageUrl;
            SetPageInfo("Edit Instructor");
            return View("Form", model);
        }

        if (!await _instructorService.UpdateAsync(model))
            return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _instructorService.DeleteAsync(id);
        if (result == DeleteResult.HasRelatedCourses)
            TempData["ErrorMessage"] = "This instructor cannot be deleted while assigned to courses.";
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
            ModelState.AddModelError(nameof(Instructor.ImageFile), ex.Message);
        }
    }

    private void SetPageInfo(string title)
    {
        ViewData["AdminSection"] = "instructors";
        ViewData["Title"] = title;
    }
}
