using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonSamochodowy.Data;
using SalonSamochodowy.Models;
using System.Diagnostics;

namespace SalonSamochodowy.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SalonContext _context;

        public HomeController(ILogger<HomeController> logger, SalonContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.LiczbaKlientow = await _context.Klienci.CountAsync();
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
}
