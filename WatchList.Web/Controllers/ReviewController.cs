using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WatchList.Data.Models;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Review;

namespace WatchList.Web.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService reviewService;
        private readonly UserManager<ApplicationUser> userManager;

        public ReviewController(
            IReviewService reviewService,
            UserManager<ApplicationUser> userManager)
        {
            this.reviewService = reviewService;
            this.userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Add(int movieId)
        {
            string userId = userManager.GetUserId(User)!;

            ReviewFormViewModel? model =
                await reviewService.GetAddFormAsync(movieId);

            if (model == null)
            {
                return NotFound();
            }

            if (await reviewService.HasReviewedAsync(userId, movieId))
            {
                return RedirectToAction("Details", "Movie",
                    new { id = movieId });
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ReviewFormViewModel model)
        {
            string userId = userManager.GetUserId(User)!;

            ReviewFormViewModel? movie =
                await reviewService.GetAddFormAsync(model.MovieId);

            if (movie == null)
            {
                return NotFound();
            }

            model.MovieTitle = movie.MovieTitle;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = await reviewService.AddAsync(userId, model);

            if (!success)
            {
                ModelState.AddModelError(string.Empty,
                    "You have already reviewed this movie.");

                return View(model);
            }

            return RedirectToAction("Details", "Movie",
                new { id = model.MovieId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            string userId = userManager.GetUserId(User)!;

            ReviewFormViewModel? model =
                await reviewService.GetEditFormAsync(id, userId);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, ReviewFormViewModel model)
        {
            string userId = userManager.GetUserId(User)!;

            ReviewFormViewModel? existingReview =
                await reviewService.GetEditFormAsync(id, userId);

            if (existingReview == null)
            {
                return NotFound();
            }

            model.MovieId = existingReview.MovieId;
            model.MovieTitle = existingReview.MovieTitle;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = await reviewService.EditAsync(id, userId, model);

            if (!success)
            {
                return NotFound();
            }

            return RedirectToAction("Details", "Movie",
                new { id = existingReview.MovieId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int movieId)
        {
            string userId = userManager.GetUserId(User)!;

            bool isAdmin = User.IsInRole("Administrator");

            bool success = await reviewService
                .DeleteAsync(id, userId, isAdmin);

            if (!success)
            {
                return NotFound();
            }

            return RedirectToAction("Details", "Movie",
                new { id = movieId });
        }
    }
}