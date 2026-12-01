using eLearning_MVC.Helpers.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eLearning_MVC.Services.Interfaces;
namespace eLearning_MVC.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class TestimonialsController : Controller
{
    private readonly IReviewService _reviewService;

    public TestimonialsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    public async Task<IActionResult> Index(string status = "all")
    {
        if (status is not ("all" or "pending" or "approved"))
            return BadRequest();
        ViewData["Status"] = status;
        var model = await _reviewService.GetModerationAsync(status);
        ViewData["PendingCount"] = model.PendingCount;
        ViewData["ApprovedCount"] = model.ApprovedCount;
        return View(model.Reviews);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        if (!await _reviewService.ApproveAsync(id))
            return NotFound();
        TempData["ReviewNotice"] = "Review approved. It is now visible on the website when the course is active.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Hide(int id)
    {
        if (!await _reviewService.HideAsync(id))
            return NotFound();
        TempData["ReviewNotice"] = "Review hidden from the website and removed from its course rating.";
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _reviewService.DeleteAsync(id))
            return NotFound();
        TempData["ReviewNotice"] = "Review deleted.";
        return RedirectToAction(nameof(Index));
    }
}
