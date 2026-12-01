using eLearning_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace eLearning_MVC.ViewComponents.Home;
public class TestimonialViewComponent : ViewComponent
{
    private readonly IReviewService _service;

    public TestimonialViewComponent(IReviewService service)
    {
        _service = service;
    }

    public async Task<IViewComponentResult> InvokeAsync() => View(await _service.GetTestimonialsAsync());
}
