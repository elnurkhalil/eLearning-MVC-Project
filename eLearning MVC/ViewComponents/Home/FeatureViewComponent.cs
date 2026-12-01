using eLearning_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace eLearning_MVC.ViewComponents.Home;
public class FeatureViewComponent : ViewComponent
{
    private readonly IFeatureService _service;

    public FeatureViewComponent(IFeatureService service)
    {
        _service = service;
    }

    public async Task<IViewComponentResult> InvokeAsync() => View(await _service.GetVisibleAsync());
}
