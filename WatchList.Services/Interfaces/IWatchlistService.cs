using WatchList.Web.ViewModels.Watchlist;

namespace WatchList.Services.Interfaces
{
    public interface IWatchlistService
    {
        Task<IEnumerable<WatchlistItemViewModel>> GetAllAsync(string userId);

        Task<bool> AddAsync(string userId, int movieId);

        Task<bool> RemoveAsync(string userId, int movieId);

        Task<bool> ToggleWatchedAsync(string userId, int movieId);

        Task<bool> IsInWatchlistAsync(string userId, int movieId);
    }
}