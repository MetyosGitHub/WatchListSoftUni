using Microsoft.AspNetCore.Mvc;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Movie;

namespace WatchList.Web.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService movieService;

        public MovieController(IMovieService movieService)
        {
            this.movieService = movieService;
        }

        [HttpGet]
        public async Task<IActionResult> All()
        {
            IEnumerable<MovieAllViewModel> movies =
                await movieService.GetAllAsync();

            return View(movies);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            MovieDetailsViewModel? movie =
                await movieService.GetDetailsAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }
    }
}