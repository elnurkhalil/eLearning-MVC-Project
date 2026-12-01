using eLearning_MVC.Data;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Helpers.Files;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Services;

public class CourseService : ICourseService
{
    private readonly ApplicationDbContext _context;
    private readonly ImageUploadHelper _images;

    public CourseService(ApplicationDbContext context, ImageUploadHelper images)
    {
        _context = context;
        _images = images;
    }

    public Task<List<Course>> GetAllAsync()
    {
        return _context.Courses.AsNoTracking().Include(course => course.Category).Include(course => course.Instructor)
            .OrderBy(item => item.SortOrder).ToListAsync();
    }

    public Task<List<Course>> GetPopularAsync()
    {
        return _context.Courses.AsNoTracking()
            .Include(course => course.Category)
            .Include(course => course.Reviews.Where(review => review.IsApproved))
            .Include(course => course.Instructor)
            .Where(item => item.IsActive)
            .OrderBy(item => item.SortOrder)
            .Take(3)
            .ToListAsync();
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        return await _context.Courses.FindAsync(id);
    }

    public async Task CreateAsync(Course model)
    {
        model.Id = 0;
        model.Category = null;
        model.Instructor = null;
        model.ImageUrl = await _images.SaveAsync(model.ImageFile, "courses") ?? string.Empty;

        try
        {
            _context.Courses.Add(model);
            await _context.SaveChangesAsync();
        }
        catch
        {
            _images.DeleteSafely(model.ImageUrl);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Course model)
    {
        var existing = await _context.Courses.FindAsync(model.Id);
        if (existing == null)
            return false;

        var previousImage = existing.ImageUrl;
        var uploadedImage = await _images.SaveAsync(model.ImageFile, "courses");
        existing.Title = model.Title;
        existing.ShortDescription = model.ShortDescription;
        existing.ReadMoreButtonText = model.ReadMoreButtonText;
        existing.JoinNowButtonText = model.JoinNowButtonText;
        existing.Description = model.Description;
        existing.Price = model.Price;
        existing.Duration = model.Duration;
        existing.StudentCount = model.StudentCount;
        existing.Rating = model.Rating;
        existing.CategoryId = model.CategoryId;
        existing.InstructorId = model.InstructorId;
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
        var existing = await _context.Courses.FindAsync(id);
        if (existing == null)
            return DeleteResult.NotFound;

        _context.Courses.Remove(existing);
        await _context.SaveChangesAsync();
        _images.DeleteSafely(existing.ImageUrl);
        return DeleteResult.Deleted;
    }

    public Task<Course?> GetDetailsAsync(int id)
    {
        return _context.Courses.AsNoTracking()
            .FirstOrDefaultAsync(course => course.Id == id && course.IsActive);
    }

    public async Task<CoursesPageViewModel> GetCatalogAsync(int? categoryId)
    {
        var categories = await _context.CourseCategories.AsNoTracking()
            .Include(category => category.Courses.Where(course => course.IsActive))
            .Where(category => category.IsActive)
            .OrderBy(category => category.SortOrder)
            .ToListAsync();

        var courses = _context.Courses.AsNoTracking()
            .Include(course => course.Category)
            .Include(course => course.Reviews.Where(review => review.IsApproved))
            .Include(course => course.Instructor)
            .Where(course => course.IsActive);

        if (categoryId.HasValue)
            courses = courses.Where(course => course.CategoryId == categoryId.Value);

        return new CoursesPageViewModel
        {
            Categories = categories,
            Courses = await courses.OrderBy(course => course.SortOrder).ToListAsync(),
            SelectedCategoryId = categoryId
        };
    }

    public Task<List<CourseCategory>> GetCategoriesAsync()
    {
        return _context.CourseCategories.AsNoTracking().OrderBy(category => category.Name).ToListAsync();
    }

    public Task<List<Instructor>> GetInstructorsAsync()
    {
        return _context.Instructors.AsNoTracking().OrderBy(instructor => instructor.Name).ToListAsync();
    }

    public async Task<Dictionary<string, string>> ValidateRelationsAsync(Course course)
    {
        var errors = new Dictionary<string, string>();

        if (course.CategoryId <= 0 || !await _context.CourseCategories.AnyAsync(category => category.Id == course.CategoryId))
            errors[nameof(course.CategoryId)] = "Select an existing category.";

        if (course.InstructorId.HasValue && !await _context.Instructors.AnyAsync(instructor => instructor.Id == course.InstructorId.Value))
            errors[nameof(course.InstructorId)] = "The selected instructor could not be found.";

        return errors;
    }
}
