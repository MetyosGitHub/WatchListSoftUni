using Microsoft.EntityFrameworkCore;
using WatchList.Data;
using WatchList.Data.Models;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Watchlist;

namespace WatchList.Services.Implementations
{
    public class WatchlistService : IWatchlistService
    {
        private readonly WatchListDbContext dbContext;

        public WatchlistService(WatchListDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<WatchlistItemViewModel>> GetAllAsync(string userId)
        {
            return await dbContext.WatchlistItems
                .AsNoTracking()
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedOn)
                .Select(w => new WatchlistItemViewModel
                {
                    MovieId = w.MovieId,
                    Title = w.Movie.Title,
                    ImageUrl = w.Movie.ImageUrl,
                    ReleaseYear = w.Movie.ReleaseYear,
                    AddedOn = w.AddedOn,
                    IsWatched = w.IsWatched,
                    AverageRating = w.Movie.Reviews
                        .Average(r => (double?)r.Rating)
                })
                .ToListAsync();
        }

        public async Task<bool> AddAsync(string userId, int movieId)
        {
            bool movieExists = await dbContext.Movies
                .AnyAsync(m => m.Id == movieId);

            if (!movieExists)
            {
                return false;
            }

            if (await IsInWatchlistAsync(userId, movieId))
            {
                return false;
            }

            WatchlistItem item = new WatchlistItem
            {
                UserId = userId,
                MovieId = movieId,
                AddedOn = DateTime.UtcNow,
                IsWatched = false
            };

            await dbContext.WatchlistItems.AddAsync(item);
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveAsync(string userId, int movieId)
        {
            WatchlistItem? item = await dbContext.WatchlistItems
                .FirstOrDefaultAsync(w =>
                    w.UserId == userId && w.MovieId == movieId);

            if (item == null)
            {
                return false;
            }

            dbContext.WatchlistItems.Remove(item);
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ToggleWatchedAsync(string userId, int movieId)
        {
            WatchlistItem? item = await dbContext.WatchlistItems
                .FirstOrDefaultAsync(w =>
                    w.UserId == userId && w.MovieId == movieId);

            if (item == null)
            {
                return false;
            }

            item.IsWatched = !item.IsWatched;

            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsInWatchlistAsync(string userId, int movieId)
        {
            return await dbContext.WatchlistItems
                .AnyAsync(w =>
                    w.UserId == userId && w.MovieId == movieId);
        }
    }
}