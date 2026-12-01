using eLearning_MVC.Models;
namespace eLearning_MVC.ViewModels;
public class AdminDashboardViewModel
{
    public int Courses { get; set; }
    public int ActiveCourses { get; set; }
    public int Instructors { get; set; }
    public int Slides { get; set; }
    public int Testimonials { get; set; }
    public int Categories { get; set; }
    public int Users { get; set; }
    public List<Course> RecentCourses { get; set; } = new();
}
public class AdminContentViewModel
{
    public string Section { get; set; } = "courses";
    public string Title { get; set; } = "Courses";
    public List<AdminContentItem> Items { get; set; } = new();
}
public class AdminContentItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
