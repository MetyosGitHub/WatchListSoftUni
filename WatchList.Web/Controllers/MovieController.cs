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
        private readonly IReviewService reviewService;
        private readonly UserManager<ApplicationUser> userManager;

        public MovieController(
            IMovieService movieService,
            IWatchlistService watchlistService,
            IReviewService reviewService,
            UserManager<ApplicationUser> userManager)
        {
            this.movieService = movieService;
            this.watchlistService = watchlistService;
            this.reviewService = reviewService;
            this.userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> All([FromQuery] MovieQueryViewModel query)            
        {
            query.Movies = await movieService.GetAllAsync(
                query.SearchTerm,
                query.GenreId,
                query.Sorting);

            query.Genres = await movieService.GetGenresAsync();

            return View(query);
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

            movie.Reviews = await reviewService.GetByMovieIdAsync(id);

            string? userId = userManager.GetUserId(User);

            if (userId != null)
            {
                movie.IsInWatchlist = await watchlistService
                    .IsInWatchlistAsync(userId, id);

                movie.HasReviewed = await reviewService
                    .HasReviewedAsync(userId, id);
            }

            return View(movie);
        }
    }
}