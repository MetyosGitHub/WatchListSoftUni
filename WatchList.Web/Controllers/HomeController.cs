using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WatchList.Web.Models;
using Microsoft.AspNetCore.Authorization;
using WatchList.Services.Interfaces;

namespace WatchList.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IMovieService movieService;

    public HomeController(
        ILogger<HomeController> logger,
        IMovieService movieService)
    {
        _logger = logger;
        this.movieService = movieService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var movies = await movieService.GetTopMoviesAsync();

        return View(movies);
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
    public IActionResult HandleStatusCode(int code)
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
