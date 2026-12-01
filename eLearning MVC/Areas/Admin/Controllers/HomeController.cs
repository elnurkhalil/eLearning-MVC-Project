using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eLearning_MVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;
    public HomeController(IDashboardService dashboardService) => _dashboardService = dashboardService;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _dashboardService.GetAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ContentOverview(string section = "courses")
    {
        if (section == "reviews")
            return RedirectToAction("Index", "Testimonials");
        var model = await _dashboardService.GetContentOverviewAsync(section);
        if (model == null)
            return NotFound();
        return View(model);
    }
}
