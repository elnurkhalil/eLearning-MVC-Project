using eLearning_MVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<CourseReview> CourseReviews => Set<CourseReview>();
    public DbSet<HomeSlide> HomeSlides => Set<HomeSlide>();
    public DbSet<HomeFeature> HomeFeatures => Set<HomeFeature>();
    public DbSet<AboutSection> AboutSections => Set<AboutSection>();
    public DbSet<CourseCategory> CourseCategories => Set<CourseCategory>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<SiteSection> SiteSections => Set<SiteSection>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<AboutHighlight>().HasBaseType((Type?)null);
        modelBuilder.Entity<AboutSection>().HasBaseType((Type?)null);
        modelBuilder.Entity<Course>().HasBaseType((Type?)null);
        modelBuilder.Entity<CourseCategory>().HasBaseType((Type?)null);
        modelBuilder.Entity<CourseReview>().HasBaseType((Type?)null);
        modelBuilder.Entity<HomeFeature>().HasBaseType((Type?)null);
        modelBuilder.Entity<HomeSlide>().HasBaseType((Type?)null);
        modelBuilder.Entity<Instructor>().HasBaseType((Type?)null);
        modelBuilder.Entity<SiteSection>().HasBaseType((Type?)null);
        modelBuilder.Entity<Testimonial>().HasBaseType((Type?)null);
        modelBuilder.Entity<CourseReview>().HasIndex(r => new { r.CourseId, r.UserId }).IsUnique();
        modelBuilder.Entity<CourseReview>().Property(r => r.IsApproved).HasDefaultValue(false);

        
        
        modelBuilder.Entity<HomeSlide>().Property(slide => slide.ButtonText).IsRequired();
        modelBuilder.Entity<HomeSlide>().Property(slide => slide.ButtonUrl).IsRequired();
        modelBuilder.Entity<Course>().Property(course => course.ReadMoreButtonText).HasDefaultValue("Read More");
        modelBuilder.Entity<Course>().Property(course => course.JoinNowButtonText).HasDefaultValue("Join Now");
    }
}