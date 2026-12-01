using eLearning_MVC.ViewModels.Admin.Contact;

namespace eLearning_MVC.Services.Interfaces;

public interface IContactService
{
    Task<FooterContactViewModel> GetAsync();
    Task SaveAsync(FooterContactViewModel contact);
}
