using eLearning_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace eLearning_MVC.Controllers;

public class CoursesController : Controller
{
    private readonly ICourseService _courses;

    public CoursesController(ICourseService courses)
    {
        _courses = courses;
    }

    public async Task<IActionResult> Details(int id)
    {
        var course = await _courses.GetDetailsAsync(id);
        if (course == null)
            return NotFound();
        return View(course);
    }

    public IActionResult Index(int? categoryId) => View(categoryId);
}
