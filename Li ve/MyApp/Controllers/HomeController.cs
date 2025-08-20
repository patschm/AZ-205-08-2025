using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyApp.Models;

namespace MyApp.Controllers;

public class HomeController(IConfiguration config, ILogger<HomeController> logger) : Controller
{
    // readonly ILogger<HomeController> _logger;

    // public HomeController(IConfiguration config, ILogger<HomeController> logger)
    // {
    //     _logger = logger;
    // }

    public IActionResult Index()
    {
        ViewBag.title= config["AppSettings:Title"];
        ViewBag.description = Environment.GetEnvironmentVariable("Description") ?? "Geen Descriptio";
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
