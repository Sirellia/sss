using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UtilitiesPortal_MVC.Data;
using UtilitiesPortal_MVC.Models;

namespace UtilitiesPortal_MVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context; // Добавляем DbContext

    public HomeController(
        ILogger<HomeController> logger,
        ApplicationDbContext context) // Добавляем DbContext в конструктор
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        var tariffs = _context.Tariffs
            .OrderBy(t => t.Type)
            .ThenBy(t => t.EffectiveFrom)
            .ToList();
            
        return View(tariffs);
    }
    
    public IActionResult IndexAdmin()
    {
        var tariffs = _context.Tariffs
            .OrderBy(t => t.Type)
            .ThenBy(t => t.EffectiveFrom)
            .ToList();
            
        return View(tariffs);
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