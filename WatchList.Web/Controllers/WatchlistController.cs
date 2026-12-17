using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WatchList.Data.Models;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Watchlist;

namespace WatchList.Web.Controllers
{
    [Authorize]
    public class WatchlistController : Controller
    {
        private readonly IWatchlistService watchlistService;
        private readonly UserManager<ApplicationUser> userManager;

        public WatchlistController(
            IWatchlistService watchlistService,
            UserManager<ApplicationUser> userManager)
        {
            this.watchlistService = watchlistService;
            this.userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> All()
        {
            string userId = userManager.GetUserId(User)!;

            IEnumerable<WatchlistItemViewModel> movies =
                await watchlistService.GetAllAsync(userId);

            return View(movies);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int movieId)
        {
            string userId = userManager.GetUserId(User)!;

            bool success = await watchlistService
                .AddAsync(userId, movieId);

            if (!success)
            {
                return BadRequest();
            }

            return RedirectToAction(nameof(All));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int movieId)
        {
            string userId = userManager.GetUserId(User)!;

            bool success = await watchlistService
                .RemoveAsync(userId, movieId);

            if (!success)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(All));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleWatched(int movieId)
        {
            string userId = userManager.GetUserId(User)!;

            bool success = await watchlistService
                .ToggleWatchedAsync(userId, movieId);

            if (!success)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(All));
        }
    }
}