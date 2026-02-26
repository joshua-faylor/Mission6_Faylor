using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission6Assignment.Models;

namespace Mission6Assignment.Controllers;

public class HomeController : Controller
{
    private MovieFormContext _context;

    public HomeController(MovieFormContext temp)
    {
        _context = temp;
    }
    
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    public IActionResult MovieForm()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult MovieForm(MovieForm response)
    {
        _context.Movies.Add(response);
        _context.SaveChanges();

        return View("Confirmation", response);
    }
}