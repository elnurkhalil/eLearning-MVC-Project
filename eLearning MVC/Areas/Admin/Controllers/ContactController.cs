using eLearning_MVC.Helpers.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.ViewModels.Admin.Contact;

namespace eLearning_MVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class ContactController : Controller
{
    private readonly IContactService _contactService;

    public ContactController(IContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _contactService.GetAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(FooterContactViewModel contact)
    {
        if (!ModelState.IsValid)
            return View(contact);
        await _contactService.SaveAsync(contact);
        TempData["ContactSaved"] = "Contact details saved.";
        return RedirectToAction(nameof(Index));
    }
}
