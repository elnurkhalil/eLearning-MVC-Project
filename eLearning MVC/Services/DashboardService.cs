using eLearning_MVC.Data;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AdminDashboardViewModel> GetAsync()
    {
        var model = new AdminDashboardViewModel
        {
            Courses = await _context.Courses.CountAsync(),
            ActiveCourses = await _context.Courses.CountAsync(item => item.IsActive),
            Instructors = await _context.Instructors.CountAsync(),
            Slides = await _context.HomeSlides.CountAsync(),
            Testimonials = await _context.CourseReviews.CountAsync(),
            Categories = await _context.CourseCategories.CountAsync(),
            Users = await _context.Users.CountAsync(),
            RecentCourses = await _context.Courses.AsNoTracking().OrderByDescending(item => item.Id).Take(5).ToListAsync()
        };
        return model;
    }

    public async Task<AdminContentViewModel?> GetContentOverviewAsync(string section)
    {
        var model = new AdminContentViewModel { Section = section };
        switch (section)
        {
            case "courses":
                model.Title = "Courses";
                model.Items = await _context.Courses.AsNoTracking()
                    .OrderByDescending(x => x.Id).Take(100)
                    .Select(x => new AdminContentItem
                    {
                        Id = x.Id,
                        Title = x.Title,
                        Description = x.ShortDescription,
                        ImageUrl = x.ImageUrl,
                        IsActive = x.IsActive
                    }).ToListAsync();
                break;
            case "categories":
                model.Title = "Categories";
                model.Items = await _context.CourseCategories.AsNoTracking()
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Id).Take(100)
                    .Select(x => new AdminContentItem
                    {
                        Id = x.Id,
                        Title = x.Name,
                        ImageUrl = x.ImageUrl,
                        IsActive = x.IsActive
                    }).ToListAsync();
                break;
            case "instructors":
                model.Title = "Instructors";
                model.Items = await _context.Instructors.AsNoTracking()
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Id).Take(100)
                    .Select(x => new AdminContentItem
                    {
                        Id = x.Id,
                        Title = x.Name,
                        Description = x.Position,
                        ImageUrl = x.ImageUrl,
                        IsActive = x.IsActive
                    }).ToListAsync();
                break;
            case "slides":
                model.Title = "Homepage Slides";
                model.Items = await _context.HomeSlides.AsNoTracking()
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Id).Take(100)
                    .Select(x => new AdminContentItem
                    {
                        Id = x.Id,
                        Title = x.Title,
                        Description = x.Description ?? "",
                        ImageUrl = x.ImageUrl,
                        IsActive = x.IsActive
                    }).ToListAsync();
                break;
            default: return null;
        }
        return model;
    }
}
