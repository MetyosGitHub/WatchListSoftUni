using WatchList.Web.ViewModels.Movie;

namespace WatchList.Services.Interfaces
{
    public interface IMovieService
    {
        Task<(IEnumerable<MovieAllViewModel> Movies, int TotalMovies)>
            GetAllAsync(
             string? searchTerm = null,
             int? genreId = null,
             string sorting = "Title",
             int currentPage = 1,
             int moviesPerPage = 12);

        Task<MovieDetailsViewModel?> GetDetailsAsync(int id);

        Task<IEnumerable<GenreViewModel>> GetGenresAsync();

        Task<IEnumerable<MovieAllViewModel>> GetTopMoviesAsync();
    }
}