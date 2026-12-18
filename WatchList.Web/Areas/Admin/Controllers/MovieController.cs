using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Admin.Movie;
using static WatchList.Common.RoleConstants;

namespace WatchList.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AdministratorRoleName)]
    public class MovieController : Controller
    {
        private readonly IAdminMovieService adminMovieService;

        public MovieController(IAdminMovieService adminMovieService)
        {
            this.adminMovieService = adminMovieService;
        }

        [HttpGet]
        public async Task<IActionResult> All()
        {
            var movies = await adminMovieService.GetAllAsync();

            return View(movies);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var model = await adminMovieService.GetAddFormAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(MovieFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool result = await adminMovieService.AddAsync(model);

                if (result)
                {
                    return RedirectToAction(nameof(All));
                }

                ModelState.AddModelError(string.Empty,
                    "Invalid movie data.");
            }

            var form = await adminMovieService.GetAddFormAsync();

            model.Directors = form.Directors;
            model.Genres = form.Genres;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await adminMovieService.GetEditFormAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, MovieFormViewModel model)
        {
            var existingMovie =
                await adminMovieService.GetEditFormAsync(id);

            if (existingMovie == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                bool result =
                    await adminMovieService.EditAsync(id, model);

                if (result)
                {
                    return RedirectToAction(nameof(All));
                }

                ModelState.AddModelError(string.Empty,
                    "Invalid movie data.");
            }

            model.Directors = existingMovie.Directors;
            model.Genres = existingMovie.Genres;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            bool result = await adminMovieService.DeleteAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(All));
        }
    }
}