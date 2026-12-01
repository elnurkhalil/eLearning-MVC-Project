using eLearning_MVC.Data;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Helpers.Files;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;
    private readonly ImageUploadHelper _images;

    public CategoryService(ApplicationDbContext context, ImageUploadHelper images)
    {
        _context = context;
        _images = images;
    }

    public Task<List<CourseCategory>> GetAllAsync()
    {
        return _context.CourseCategories.AsNoTracking()
            .OrderBy(item => item.SortOrder).ToListAsync();
    }

    public Task<List<CourseCategory>> GetVisibleAsync()
    {
        return _context.CourseCategories.AsNoTracking()
            .Include(category => category.Courses.Where(course => course.IsActive))
            .Where(item => item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ToListAsync();
    }

    public async Task<CourseCategory?> GetByIdAsync(int id)
    {
        return await _context.CourseCategories.FindAsync(id);
    }

    public async Task CreateAsync(CourseCategory model)
    {
        model.Id = 0;
        model.ImageUrl = await _images.SaveAsync(model.ImageFile, "categories") ?? string.Empty;

        try
        {
            _context.CourseCategories.Add(model);
            await _context.SaveChangesAsync();
        }
        catch
        {
            _images.DeleteSafely(model.ImageUrl);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(CourseCategory model)
    {
        var existing = await _context.CourseCategories.FindAsync(model.Id);
        if (existing == null)
            return false;

        var previousImage = existing.ImageUrl;
        var uploadedImage = await _images.SaveAsync(model.ImageFile, "categories");
        existing.Name = model.Name;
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
        var existing = await _context.CourseCategories.FindAsync(id);
        if (existing == null)
            return DeleteResult.NotFound;

        if (await _context.Courses.AnyAsync(course => course.CategoryId == id))
            return DeleteResult.HasRelatedCourses;

        _context.CourseCategories.Remove(existing);
        await _context.SaveChangesAsync();
        _images.DeleteSafely(existing.ImageUrl);
        return DeleteResult.Deleted;
    }
}
