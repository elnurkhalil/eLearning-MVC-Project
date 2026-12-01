using eLearning_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace eLearning_MVC.ViewComponents.Home;
public class AboutViewComponent : ViewComponent
{
    private readonly IAboutService _service;

    public AboutViewComponent(IAboutService service)
    {
        _service = service;
    }

    public async Task<IViewComponentResult> InvokeAsync() => View(await _service.GetVisibleAsync());
}
