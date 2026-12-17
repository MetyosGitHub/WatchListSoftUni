using WatchList.Web.ViewModels.Review;

namespace WatchList.Services.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewViewModel>> GetByMovieIdAsync(int movieId);

        Task<ReviewFormViewModel?> GetAddFormAsync(int movieId);

        Task<bool> AddAsync(string userId, ReviewFormViewModel model);

        Task<ReviewFormViewModel?> GetEditFormAsync(int reviewId, string userId);

        Task<bool> EditAsync(int reviewId, string userId, ReviewFormViewModel model);

        Task<bool> DeleteAsync(int reviewId, string userId, bool isAdmin = false);

        Task<bool> HasReviewedAsync(string userId, int movieId);
    }
}