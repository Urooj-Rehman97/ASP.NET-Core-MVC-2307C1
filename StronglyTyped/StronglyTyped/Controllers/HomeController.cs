using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StronglyTyped.Models;

namespace StronglyTyped.Controllers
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
            var students = new Student();
            new Student { StdId = 1, StdName = "Abc", BatchCode = "2307C1", Semester = "HDSE-I" };
            new Student { StdId = 2, StdName = "Xyz", BatchCode = "2410B2", Semester = "CPISM" };

            return View(students);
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
