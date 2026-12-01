using Microsoft.AspNetCore.Mvc;
using eLearning_MVC.Services.Interfaces;
namespace eLearning_MVC.ViewComponents.Courses;
public class CatalogViewComponent : ViewComponent
{
    private readonly ICourseService _catalog;

    public CatalogViewComponent(ICourseService catalog)
    {
        _catalog = catalog;
    }

    public async Task<IViewComponentResult> InvokeAsync(int? categoryId) => View(await _catalog.GetCatalogAsync(categoryId));
}