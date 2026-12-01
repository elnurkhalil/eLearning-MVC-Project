using eLearning_MVC.Data;
using eLearning_MVC.Helpers.Files;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Services;

public class AboutService : IAboutService
{
    private readonly ApplicationDbContext _context;
    private readonly ImageUploadHelper _images;

    public AboutService(ApplicationDbContext context, ImageUploadHelper images)
    {
        _context = context;
        _images = images;
    }

    public Task<AboutSection?> GetAsync()
    {
        return _context.AboutSections.Include(about => about.Highlights)
            .OrderBy(about => about.Id).FirstOrDefaultAsync();
    }

    public Task<AboutSection?> GetByIdAsync(int id)
    {
        return _context.AboutSections.Include(about => about.Highlights)
            .FirstOrDefaultAsync(about => about.Id == id);
    }

    public Task<AboutSection?> GetVisibleAsync()
    {
        return _context.AboutSections.AsNoTracking().Include(about => about.Highlights)
            .OrderBy(about => about.Id).FirstOrDefaultAsync(about => about.IsActive);
    }

    public async Task<bool> SaveAsync(AboutSection model)
    {
        var existing = model.Id == 0 ? null : await GetByIdAsync(model.Id);
        if (model.Id != 0 && existing == null)
            return false;

        var previousImage = existing?.ImageUrl;
        var uploadedImage = await _images.SaveAsync(model.ImageFile, "about");

        if (existing == null)
        {
            model.ImageUrl = uploadedImage ?? string.Empty;
            _context.AboutSections.Add(model);
        }
        else
        {
            existing.Subtitle = model.Subtitle;
            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.SecondDescription = model.SecondDescription;
            existing.IsActive = model.IsActive;
            _context.RemoveRange(existing.Highlights);
            existing.Highlights = model.Highlights;

            if (uploadedImage != null)
                existing.ImageUrl = uploadedImage;
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            _images.DeleteSafely(uploadedImage);
            throw;
        }

        if (existing != null && uploadedImage != null)
            _images.DeleteSafely(previousImage);

        return true;
    }

    public Task HideAsync()
    {
        return _context.AboutSections.Where(about => about.IsActive)
            .ExecuteUpdateAsync(rows => rows.SetProperty(about => about.IsActive, false));
    }
}
