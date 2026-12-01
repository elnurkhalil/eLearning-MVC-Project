using eLearning_MVC.Data;
using eLearning_MVC.Helpers.Icons;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Helpers.Files;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Services;

public class FeatureService : IFeatureService
{
    private readonly ApplicationDbContext _context;
    private readonly ImageUploadHelper _images;

    public FeatureService(ApplicationDbContext context, ImageUploadHelper images)
    {
        _context = context;
        _images = images;
    }

    public Task<List<HomeFeature>> GetAllAsync()
    {
        return _context.HomeFeatures.AsNoTracking()
            .OrderBy(item => item.SortOrder).ThenBy(item => item.Id).ToListAsync();
    }

    public Task<List<HomeFeature>> GetVisibleAsync()
    {
        return _context.HomeFeatures.AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.SortOrder)
            .Take(4)
            .ToListAsync();
    }

    public async Task<HomeFeature?> GetByIdAsync(int id)
    {
        return await _context.HomeFeatures.FindAsync(id);
    }

    public async Task CreateAsync(HomeFeature model)
    {
        if (!FeatureIcons.IsValid(model.IconCssClass))
            throw new ArgumentException("Choose an icon from the list.");

        model.Id = 0;
        model.ImageUrl = string.Empty;
        _context.HomeFeatures.Add(model);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(HomeFeature model)
    {
        if (!FeatureIcons.IsValid(model.IconCssClass))
            throw new ArgumentException("Choose an icon from the list.");

        var existing = await _context.HomeFeatures.FindAsync(model.Id);
        if (existing == null)
            return false;

        existing.Title = model.Title;
        existing.Description = model.Description;
        existing.IconCssClass = model.IconCssClass;
        existing.SortOrder = model.SortOrder;
        existing.IsActive = model.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<DeleteResult> DeleteAsync(int id)
    {
        var existing = await _context.HomeFeatures.FindAsync(id);
        if (existing == null)
            return DeleteResult.NotFound;

        _context.HomeFeatures.Remove(existing);
        await _context.SaveChangesAsync();
        _images.DeleteSafely(existing.ImageUrl);
        return DeleteResult.Deleted;
    }
}
