using eLearning_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace eLearning_MVC.ViewComponents.Home;
public class TeamViewComponent : ViewComponent
{
    private readonly IInstructorService _service;

    public TeamViewComponent(IInstructorService service)
    {
        _service = service;
    }

    public async Task<IViewComponentResult> InvokeAsync() => View(await _service.GetVisibleAsync());
}
