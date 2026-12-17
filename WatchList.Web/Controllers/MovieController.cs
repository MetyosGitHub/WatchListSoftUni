using Microsoft.AspNetCore.Mvc;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Movie;
using Microsoft.AspNetCore.Identity;
using WatchList.Data.Models;

namespace WatchList.Web.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService movieService;
        private readonly IWatchlistService watchlistService;
        private readonly UserManager<ApplicationUser> userManager;

        public MovieController(
            IMovieService movieService,
            IWatchlistService watchlistService,
            UserManager<ApplicationUser> userManager)
        {
            this.movieService = movieService;
            this.watchlistService = watchlistService;
            this.userManager = userManager;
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

            string? userId = userManager.GetUserId(User);

            if (userId != null)
            {
                movie.IsInWatchlist = await watchlistService
                    .IsInWatchlistAsync(userId, id);
            }

            return View(movie);
        }
    }
}