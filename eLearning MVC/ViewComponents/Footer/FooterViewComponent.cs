using eLearning_MVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace eLearning_MVC.ViewComponents.Footer;

public class FooterViewComponent : ViewComponent
{
    private readonly IContactService _contacts;

    public FooterViewComponent(IContactService contacts)
    {
        _contacts = contacts;
    }

    public async Task<IViewComponentResult> InvokeAsync() => View(await _contacts.GetAsync());
}
