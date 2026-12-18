using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WatchList.Web.Models;
using Microsoft.AspNetCore.Authorization;

namespace WatchList.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = 500;

        return View("Error500");
    }
    [AllowAnonymous]
    [ResponseCache(Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult StatusCode(int code)
    {
        Response.StatusCode = code;

        if (code == 404)
        {
            return View("Error404");
        }

        if (code == 500)
        {
            return View("Error500");
        }

        return View("ErrorStatus", code);
    }
}
