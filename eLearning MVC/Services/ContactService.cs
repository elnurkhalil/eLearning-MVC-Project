using System.Data;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.Data;
using eLearning_MVC.Models;
using eLearning_MVC.ViewModels.Admin.Contact;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Services;

public class ContactService : IContactService
{
    private readonly ApplicationDbContext _context;

    public ContactService(ApplicationDbContext context)
    {
        _context = context;
    }

    private const string Page = "footer-contact";

    public async Task<FooterContactViewModel> GetAsync()
    {
        var values = await _context.SiteSections.AsNoTracking().Where(x => x.PageKey == Page)
            .ToDictionaryAsync(x => x.SectionKey, x => x.Heading);
        var contact = new FooterContactViewModel();
        contact.Address = values.GetValueOrDefault("address", contact.Address);
        contact.Phone = values.GetValueOrDefault("phone", contact.Phone);
        contact.Email = values.GetValueOrDefault("email", contact.Email);
        contact.Twitter = values.GetValueOrDefault("twitter");
        contact.Facebook = values.GetValueOrDefault("facebook");
        contact.YouTube = values.GetValueOrDefault("youtube");
        contact.LinkedIn = values.GetValueOrDefault("linkedin");
        return contact;
    }

    public async Task SaveAsync(FooterContactViewModel contact)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var rows = await _context.SiteSections.Where(x => x.PageKey == Page).ToListAsync();
        var values = new Dictionary<string, string>
        {
            ["address"] = contact.Address,
            ["phone"] = contact.Phone,
            ["email"] = contact.Email,
            ["twitter"] = contact.Twitter ?? string.Empty,
            ["facebook"] = contact.Facebook ?? string.Empty,
            ["youtube"] = contact.YouTube ?? string.Empty,
            ["linkedin"] = contact.LinkedIn ?? string.Empty
        };
        foreach (var (key, value) in values)
        {
            var row = rows.SingleOrDefault(x => x.SectionKey == key);
            if (row == null)
            {
                row = new SiteSection { PageKey = Page, SectionKey = key };
                _context.SiteSections.Add(row);
            }
            row.Heading = value.Trim();
        }
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
