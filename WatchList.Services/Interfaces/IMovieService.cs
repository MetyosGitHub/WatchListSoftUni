using WatchList.Web.ViewModels.Movie;

namespace WatchList.Services.Interfaces
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieAllViewModel>> GetAllAsync(
            string? searchTerm = null,
            int? genreId = null,
            string sorting = "Title");

        Task<MovieDetailsViewModel?> GetDetailsAsync(int id);

        Task<IEnumerable<GenreViewModel>> GetGenresAsync();
    }
}