using System.Diagnostics;
using LibiraryProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibiraryProject.Controllers
{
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        }
        public IActionResult Register()
        {
            return View("Index");
        }
        [HttpPost]
        public IActionResult Register(Reader model)
        {
            if (ModelState.IsValid)
            {
                return Content("successful;");
            }
            return View("Index");
        }
    }
}
