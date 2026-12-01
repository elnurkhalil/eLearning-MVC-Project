using eLearning_MVC.Models;

namespace eLearning_MVC.ViewModels
{
    public class CoursesPageViewModel
    {
        public List<CourseCategory> Categories { get; set; } = new();
        public List<Course> Courses { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
        public List<Testimonial> Testimonials { get; set; } = new();
    }
}