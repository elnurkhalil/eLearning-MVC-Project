using eLearning_MVC.Data;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Helpers.Files;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Services;

public class InstructorService : IInstructorService
{
    private readonly ApplicationDbContext _context;
    private readonly ImageUploadHelper _images;

    public InstructorService(ApplicationDbContext context, ImageUploadHelper images)
    {
        _context = context;
        _images = images;
    }

    public Task<List<Instructor>> GetAllAsync()
    {
        return _context.Instructors.AsNoTracking()
            .OrderBy(item => item.SortOrder).ToListAsync();
    }

    public Task<List<Instructor>> GetVisibleAsync()
    {
        return _context.Instructors.AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.SortOrder)
            .ToListAsync();
    }

    public async Task<Instructor?> GetByIdAsync(int id)
    {
        return await _context.Instructors.FindAsync(id);
    }

    public async Task CreateAsync(Instructor model)
    {
        model.Id = 0;
        model.ImageUrl = await _images.SaveAsync(model.ImageFile, "instructors") ?? string.Empty;

        try
        {
            _context.Instructors.Add(model);
            await _context.SaveChangesAsync();
        }
        catch
        {
            _images.DeleteSafely(model.ImageUrl);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Instructor model)
    {
        var existing = await _context.Instructors.FindAsync(model.Id);
        if (existing == null)
            return false;

        var previousImage = existing.ImageUrl;
        var uploadedImage = await _images.SaveAsync(model.ImageFile, "instructors");
        existing.Name = model.Name;
        existing.Position = model.Position;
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
        var existing = await _context.Instructors.FindAsync(id);
        if (existing == null)
            return DeleteResult.NotFound;

        if (await _context.Courses.AnyAsync(course => course.InstructorId == id))
            return DeleteResult.HasRelatedCourses;

        _context.Instructors.Remove(existing);
        await _context.SaveChangesAsync();
        _images.DeleteSafely(existing.ImageUrl);
        return DeleteResult.Deleted;
    }
}
