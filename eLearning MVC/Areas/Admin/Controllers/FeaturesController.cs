using eLearning_MVC.ViewModels.Admin.Features;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.Helpers.Icons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace eLearning_MVC.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class FeaturesController : Controller
{
    private readonly IFeatureService _featureService;

    public FeaturesController(IFeatureService featureService)
    {
        _featureService = featureService;
    }

    public async Task<IActionResult> Index()
    {
        SetPageInfo("Homepage Cards");
        return View(await _featureService.GetAllAsync());
    }
    [HttpGet]
    public IActionResult Create()
    {
        SetPageInfo("New Feature Card");
        return View("Form", new HomeFeature());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HomeFeatureFormVM input)
    {
        var feature = input.ToEntity();
        feature.Id = 0;
        ValidateIcon(feature);
        SetPageInfo("New Feature Card");
        if (!ModelState.IsValid)
            return View("Form", feature);
        await _featureService.CreateAsync(feature);
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var feature = await _featureService.GetByIdAsync(id);
        if (feature == null)
            return NotFound();
        SetPageInfo("Edit Feature Card");
        return View("Form", feature);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HomeFeatureFormVM input)
    {
        if (id != input.Id)
            return BadRequest();
        var existing = await _featureService.GetByIdAsync(id);
        if (existing == null)
            return NotFound();
        var feature = input.ToEntity();
        feature.ImageUrl = existing.ImageUrl;
        ValidateIcon(feature);
        SetPageInfo("Edit Feature Card");
        if (!ModelState.IsValid)
            return View("Form", feature);
        if (!await _featureService.UpdateAsync(feature))
            return NotFound();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _featureService.DeleteAsync(id) == DeleteResult.NotFound)
            return NotFound();
        return RedirectToAction(nameof(Index));
    }
    private void ValidateIcon(HomeFeature feature)
    {
        if (!FeatureIcons.IsValid(feature.IconCssClass))
            ModelState.AddModelError(nameof(feature.IconCssClass), "Choose an icon from the list.");
    }
    private void SetPageInfo(string title)
    {
        ViewData["AdminSection"] = "features";
        ViewData["Title"] = title;
    }
}
