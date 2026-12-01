using eLearning_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace eLearning_MVC.ViewComponents.Home;
public class PopularCourseViewComponent : ViewComponent
{
    private readonly ICourseService _service;

    public PopularCourseViewComponent(ICourseService service)
    {
        _service = service;
    }

    public async Task<IViewComponentResult> InvokeAsync() => View(await _service.GetPopularAsync());
}
