using Microsoft.EntityFrameworkCore;
using WatchList.Data;
using WatchList.Data.Models;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Review;

namespace WatchList.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly WatchListDbContext dbContext;

        public ReviewService(WatchListDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<ReviewViewModel>> GetByMovieIdAsync(int movieId)
        {
            return await dbContext.Reviews
                .AsNoTracking()
                .Where(r => r.MovieId == movieId)
                .OrderByDescending(r => r.CreatedOn)
                .Select(r => new ReviewViewModel
                {
                    Id = r.Id,
                    MovieId = r.MovieId,
                    UserId = r.UserId,
                    UserName = r.User.UserName ?? "Unknown user",
                    Content = r.Content,
                    Rating = r.Rating,
                    CreatedOn = r.CreatedOn,
                    ContainsSpoilers = r.ContainsSpoilers
                })
                .ToListAsync();
        }

        public async Task<ReviewFormViewModel?> GetAddFormAsync(int movieId)
        {
            return await dbContext.Movies
                .AsNoTracking()
                .Where(m => m.Id == movieId)
                .Select(m => new ReviewFormViewModel
                {
                    MovieId = m.Id,
                    MovieTitle = m.Title
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> AddAsync(string userId, ReviewFormViewModel model)
        {
            bool movieExists = await dbContext.Movies
                .AnyAsync(m => m.Id == model.MovieId);

            if (!movieExists)
            {
                return false;
            }

            if (await HasReviewedAsync(userId, model.MovieId))
            {
                return false;
            }

            Review review = new Review
            {
                MovieId = model.MovieId,
                UserId = userId,
                Content = model.Content,
                Rating = model.Rating,
                ContainsSpoilers = model.ContainsSpoilers,
                CreatedOn = DateTime.UtcNow
            };

            await dbContext.Reviews.AddAsync(review);
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ReviewFormViewModel?> GetEditFormAsync(
            int reviewId, string userId)
        {
            return await dbContext.Reviews
                .AsNoTracking()
                .Where(r => r.Id == reviewId && r.UserId == userId)
                .Select(r => new ReviewFormViewModel
                {
                    MovieId = r.MovieId,
                    MovieTitle = r.Movie.Title,
                    Content = r.Content,
                    Rating = r.Rating,
                    ContainsSpoilers = r.ContainsSpoilers
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> EditAsync(
            int reviewId, string userId, ReviewFormViewModel model)
        {
            Review? review = await dbContext.Reviews
                .FirstOrDefaultAsync(r =>
                    r.Id == reviewId && r.UserId == userId);

            if (review == null)
            {
                return false;
            }

            review.Content = model.Content;
            review.Rating = model.Rating;
            review.ContainsSpoilers = model.ContainsSpoilers;

            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(
            int reviewId, string userId, bool isAdmin = false)
        {
            Review? review = await dbContext.Reviews
                .FirstOrDefaultAsync(r =>
                    r.Id == reviewId &&
                    (r.UserId == userId || isAdmin));

            if (review == null)
            {
                return false;
            }

            dbContext.Reviews.Remove(review);
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> HasReviewedAsync(string userId, int movieId)
        {
            return await dbContext.Reviews
                .AnyAsync(r =>
                    r.UserId == userId && r.MovieId == movieId);
        }
    }
}