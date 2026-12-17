using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WatchList.Data.Models;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Profile;

namespace WatchList.Web.Controllers
{
    public class ProfileController : Controller
    {
        private readonly IProfileService profileService;
        private readonly UserManager<ApplicationUser> userManager;

        public ProfileController(
            IProfileService profileService,
            UserManager<ApplicationUser> userManager)
        {
            this.profileService = profileService;
            this.userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            ProfileViewModel? profile =
                await profileService.GetProfileAsync(id);

            if (profile == null)
            {
                return NotFound();
            }

            return View(profile);
        }

        [Authorize]
        [HttpGet]
        public IActionResult MyProfile()
        {
            string userId = userManager.GetUserId(User)!;

            return RedirectToAction(nameof(Details),
                new { id = userId });
        }
    }
}