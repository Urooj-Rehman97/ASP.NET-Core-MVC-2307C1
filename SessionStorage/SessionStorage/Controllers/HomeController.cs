using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SessionStorage.Models;
using Microsoft.AspNetCore.Http;

namespace SessionStorage.Controllers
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
            HttpContext.Session.SetString("UserName", "Urooj Rehman");
            return View();
        }

        public IActionResult About()
        {
            if(HttpContext.Session.GetString("UserName") != null)
            {
                ViewBag.user = HttpContext.Session.GetString("UserName");
            }
            return View();
        }

        public IActionResult Contact()
        {
            if (HttpContext.Session.GetString("UserName") != null)
            {
                ViewBag.user = HttpContext.Session.GetString("UserName");
            }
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
