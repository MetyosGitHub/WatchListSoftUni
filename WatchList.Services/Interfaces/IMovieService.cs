using WatchList.Web.ViewModels.Movie;

namespace WatchList.Services.Interfaces
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieAllViewModel>> GetAllAsync();
    }
}