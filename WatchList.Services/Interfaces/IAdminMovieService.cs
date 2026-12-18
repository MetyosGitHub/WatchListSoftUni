using WatchList.Web.ViewModels.Admin.Movie;

namespace WatchList.Services.Interfaces
{
    public interface IAdminMovieService
    {
        Task<IEnumerable<AdminMovieViewModel>> GetAllAsync();

        Task<MovieFormViewModel> GetAddFormAsync();

        Task<MovieFormViewModel?> GetEditFormAsync(int id);

        Task<bool> AddAsync(MovieFormViewModel model);

        Task<bool> EditAsync(int id, MovieFormViewModel model);

        Task<bool> DeleteAsync(int id);
    }
}