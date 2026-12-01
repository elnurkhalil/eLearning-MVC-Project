using System.Security.Claims;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace eLearning_MVC.Controllers;
[Authorize]
public class ReviewController : Controller
{
    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ReviewFormVM input)
    {
        if (input.Stars != decimal.Round(input.Stars, 2))
            ModelState.AddModelError(nameof(input.Stars), "Use a rating with at most two decimal places.");
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(value => value.Errors)
                .Select(error => string.IsNullOrEmpty(error.ErrorMessage)
                    ? "Enter a valid rating and review."
                    : error.ErrorMessage)
                .ToArray();
            return BadRequest(new { success = false, errors });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();
        var result = await _reviewService.SaveAsync(input, userId);
        if (result == ReviewSaveResult.CourseUnavailable)
            return NotFound(new { success = false, errors = new[] { "This course is no longer available." } });
        if (result == ReviewSaveResult.Conflict)
            return Conflict(new { success = false, errors = new[] { "Please reload the course and try again." } });
        return Ok(new
        {
            success = true,
            message = "Your review has been submitted."
        });
    }
}
