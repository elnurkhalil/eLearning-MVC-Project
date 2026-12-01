using Microsoft.AspNetCore.Mvc;
namespace eLearning_MVC.ViewComponents.Header;
public class HeaderViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
