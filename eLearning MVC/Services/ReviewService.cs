using eLearning_MVC.Data;
using eLearning_MVC.Helpers.Enums;
using eLearning_MVC.Models;
using eLearning_MVC.Services.Interfaces;
using eLearning_MVC.ViewModels;
using eLearning_MVC.ViewModels.Admin.Reviews;
using Microsoft.EntityFrameworkCore;

namespace eLearning_MVC.Services;

public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _context;

    public ReviewService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Testimonial>> GetTestimonialsAsync()
    {
        var items = await _context.Testimonials.AsNoTracking()
            .Where(testimonial => testimonial.IsActive)
            .OrderBy(testimonial => testimonial.SortOrder)
            .ToListAsync();

        var reviews = await _context.CourseReviews.AsNoTracking()
            .Where(review => review.IsApproved && review.Course.IsActive)
            .OrderBy(review => review.CourseId).ThenBy(review => review.UserId)
            .Select(review => new Testimonial
            {
                ClientName = review.User.FullName,
                Position = review.Course.Title + " · " + review.Stars + "/5",
                ImageUrl = review.User.PhotoUrl ?? "~/img/testimonial-1.jpg",
                Message = review.Message
            }).ToListAsync();

        items.InsertRange(0, reviews);
        return items;
    }

    public async Task<ReviewModerationViewModel> GetModerationAsync(string status)
    {
        var query = _context.CourseReviews.AsNoTracking()
            .Include(review => review.User).Include(review => review.Course).AsQueryable();

        if (status == "pending")
            query = query.Where(review => !review.IsApproved);
        if (status == "approved")
            query = query.Where(review => review.IsApproved);

        return new ReviewModerationViewModel
        {
            PendingCount = await _context.CourseReviews.CountAsync(review => !review.IsApproved),
            ApprovedCount = await _context.CourseReviews.CountAsync(review => review.IsApproved),
            Reviews = await query.OrderBy(review => review.IsApproved)
                .ThenByDescending(review => review.Id).ToListAsync()
        };
    }

    public async Task<ReviewSaveResult> SaveAsync(ReviewFormVM input, string userId)
    {
        if (!await _context.Courses.AnyAsync(course => course.Id == input.CourseId && course.IsActive))
            return ReviewSaveResult.CourseUnavailable;

        var review = await _context.CourseReviews
            .SingleOrDefaultAsync(item => item.CourseId == input.CourseId && item.UserId == userId);

        if (review == null)
        {
            review = new CourseReview { CourseId = input.CourseId, UserId = userId };
            _context.CourseReviews.Add(review);
        }

        review.Stars = input.Stars;
        review.Message = input.Message.Trim();
        review.IsApproved = false;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ReviewSaveResult.Conflict;
        }

        return ReviewSaveResult.Saved;
    }

    public Task<bool> ApproveAsync(int id) => SetApprovalAsync(id, true);

    public Task<bool> HideAsync(int id) => SetApprovalAsync(id, false);

    private async Task<bool> SetApprovalAsync(int id, bool approved)
    {
        var review = await _context.CourseReviews.FindAsync(id);
        if (review == null)
            return false;

        review.IsApproved = approved;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var review = await _context.CourseReviews.FindAsync(id);
        if (review == null)
            return false;

        _context.CourseReviews.Remove(review);
        await _context.SaveChangesAsync();
        return true;
    }
}
