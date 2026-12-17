using Microsoft.EntityFrameworkCore;
using WatchList.Data;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Profile;

namespace WatchList.Services.Implementations
{
    public class ProfileService : IProfileService
    {
        private readonly WatchListDbContext dbContext;

        public ProfileService(WatchListDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ProfileViewModel?> GetProfileAsync(
            string userId)
        {
            ProfileViewModel? profile = await dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new ProfileViewModel
                {
                    UserId = u.Id,
                    UserName = u.DisplayName ?? "Member",
                    ReviewsCount = u.Reviews.Count(),

                    WatchedMoviesCount = u.WatchlistItems
                        .Count(w => w.IsWatched),

                    Reviews = u.Reviews
                        .OrderByDescending(r => r.CreatedOn)
                        .Select(r => new ProfileReviewViewModel
                        {
                            MovieId = r.MovieId,
                            MovieTitle = r.Movie.Title,
                            ImageUrl = r.Movie.ImageUrl,
                            Content = r.Content,
                            Rating = r.Rating,
                            CreatedOn = r.CreatedOn,
                            ContainsSpoilers = r.ContainsSpoilers
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (profile == null)
            {
                return null;
            }

            profile.FavoriteGenre = await dbContext.WatchlistItems
                .AsNoTracking()
                .Where(w => w.UserId == userId && w.IsWatched)
                .SelectMany(w => w.Movie.MovieGenres)
                .GroupBy(mg => mg.Genre.Name)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .Select(g => g.Key)
                .FirstOrDefaultAsync();

            return profile;
        }
    }
}