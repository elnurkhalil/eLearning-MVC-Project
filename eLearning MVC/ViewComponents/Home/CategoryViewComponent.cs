using eLearning_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace eLearning_MVC.ViewComponents.Home;
public class CategoryViewComponent : ViewComponent
{
    private readonly ICategoryService _service;

    public CategoryViewComponent(ICategoryService service)
    {
        _service = service;
    }

    public async Task<IViewComponentResult> InvokeAsync() => View(await _service.GetVisibleAsync());
}
