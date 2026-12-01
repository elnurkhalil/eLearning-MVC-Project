using eLearning_MVC.ViewModels.Admin.Courses;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.Helpers.Files;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace eLearning_MVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class CoursesController : Controller
{
    private readonly ICourseService _courseService;
    private readonly ImageUploadHelper _images;

    public CoursesController(ICourseService courseService, ImageUploadHelper images)
    {
        _courseService = courseService;
        _images = images;
    }

    public async Task<IActionResult> Index()
    {
        SetPageInfo("Courses");
        var courses = await _courseService.GetAllAsync();
        return View(courses);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        SetPageInfo("New Course");
        await LoadDropdowns();
        return View("Form", new Course());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseFormVM input)
    {
        var course = input.ToEntity();
        await ValidateRelations(course);
        if (course.ImageFile is not { Length: > 0 })
            ModelState.AddModelError("ImageFile", "Choose an image.");
        ValidateImage(course.ImageFile);
        if (!ModelState.IsValid)
        {
            SetPageInfo("New Course");
            await LoadDropdowns(course.CategoryId, course.InstructorId);
            return View("Form", course);
        }

        await _courseService.CreateAsync(course);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _courseService.GetByIdAsync(id);
        if (course == null)
            return NotFound();
        SetPageInfo("Edit Course");
        await LoadDropdowns(course.CategoryId, course.InstructorId);
        return View("Form", course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseFormVM input)
    {
        var model = input.ToEntity();
        if (id != model.Id)
            return BadRequest();
        var course = await _courseService.GetByIdAsync(id);
        if (course == null)
            return NotFound();
        await ValidateRelations(model);
        ValidateImage(model.ImageFile);
        if (!ModelState.IsValid)
        {
            model.ImageUrl = course.ImageUrl;
            SetPageInfo("Edit Course");
            await LoadDropdowns(model.CategoryId, model.InstructorId);
            return View("Form", model);
        }

        if (!await _courseService.UpdateAsync(model))
            return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _courseService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdowns(int? categoryId = null, int? instructorId = null)
    {
        ViewBag.Categories = new SelectList(await _courseService.GetCategoriesAsync(), "Id", "Name", categoryId);
        ViewBag.Instructors = new SelectList(await _courseService.GetInstructorsAsync(), "Id", "Name", instructorId);
    }

    private async Task ValidateRelations(Course course)
    {
        foreach (var (field, message) in await _courseService.ValidateRelationsAsync(course))
            ModelState.AddModelError(field, message);
    }

    private void ValidateImage(IFormFile? file)
    {
        try
        {
            _images.Validate(file);
        }
        catch (InvalidDataException ex)
        {
            ModelState.AddModelError(nameof(Course.ImageFile), ex.Message);
        }
    }

    private void SetPageInfo(string title)
    {
        ViewData["AdminSection"] = "courses";
        ViewData["Title"] = title;
    }
}
