using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static WatchList.Common.RoleConstants;

namespace WatchList.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AdministratorRoleName)]
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}