using eLearning_MVC.Data;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Helpers.Files;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Services;

public class SliderService : ISliderService
{
    private readonly ApplicationDbContext _context;
    private readonly ImageUploadHelper _images;

    public SliderService(ApplicationDbContext context, ImageUploadHelper images)
    {
        _context = context;
        _images = images;
    }

    public Task<List<HomeSlide>> GetAllAsync()
    {
        return _context.HomeSlides.AsNoTracking()
            .OrderBy(item => item.SortOrder).ThenBy(item => item.Id).ToListAsync();
    }

    public Task<List<HomeSlide>> GetVisibleAsync()
    {
        return _context.HomeSlides.AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ToListAsync();
    }

    public async Task<HomeSlide?> GetByIdAsync(int id)
    {
        return await _context.HomeSlides.FindAsync(id);
    }

    public async Task CreateAsync(HomeSlide model)
    {
        model.Id = 0;
        model.ButtonText ??= string.Empty;
        model.ButtonUrl ??= string.Empty;
        model.ImageUrl = await _images.SaveAsync(model.ImageFile, "slides") ?? string.Empty;

        try
        {
            _context.HomeSlides.Add(model);
            await _context.SaveChangesAsync();
        }
        catch
        {
            _images.DeleteSafely(model.ImageUrl);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(HomeSlide model)
    {
        var existing = await _context.HomeSlides.FindAsync(model.Id);
        if (existing == null)
            return false;

        var previousImage = existing.ImageUrl;
        var uploadedImage = await _images.SaveAsync(model.ImageFile, "slides");
        existing.Title = model.Title;
        existing.Subtitle = model.Subtitle;
        existing.Description = model.Description;
        existing.ButtonText = model.ButtonText ?? string.Empty;
        existing.ButtonUrl = model.ButtonUrl ?? string.Empty;
        existing.SecondaryButtonText = model.SecondaryButtonText;
        existing.SecondaryButtonUrl = model.SecondaryButtonUrl;
        existing.SortOrder = model.SortOrder;
        existing.IsActive = model.IsActive;

        if (uploadedImage != null)
            existing.ImageUrl = uploadedImage;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            _images.DeleteSafely(uploadedImage);
            throw;
        }

        if (uploadedImage != null)
            _images.DeleteSafely(previousImage);

        return true;
    }

    public async Task<DeleteResult> DeleteAsync(int id)
    {
        var existing = await _context.HomeSlides.FindAsync(id);
        if (existing == null)
            return DeleteResult.NotFound;

        _context.HomeSlides.Remove(existing);
        await _context.SaveChangesAsync();
        _images.DeleteSafely(existing.ImageUrl);
        return DeleteResult.Deleted;
    }
}
