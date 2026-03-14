using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Diagnostics;
using ViewData_BagView_TempData.Models;

namespace ViewData_BagView_TempData.Controllers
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
            ViewData["Name"] = "Abc";
            ViewData["Age"] = 23;
            string[] arr = { "C#", "Angular", "ASP.NET", "SQL SERVER"};
            ViewData["Courses"] = arr;

            ViewBag.fullname = "Urooj Rehman";
            ViewBag.Course = arr;
            TempData["data1"] = "Temp Data";
            TempData.Keep("data1");

            return View();
        }

        public IActionResult Privacy()
        {
            TempData.Keep("data1");
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}