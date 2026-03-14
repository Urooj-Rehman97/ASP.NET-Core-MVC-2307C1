using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ModelsInASP.Models;
using ModelsInASP.Repository;

namespace ModelsInASP.Controllers
{
    public class HomeController : Controller
    {
        
        private readonly ILogger<HomeController> _logger;
        private readonly IStudent _student = null;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            _student = new StudentInterface();
        }

        public List<Students> GetAllStudents()
        {
            return _student.getAllStudents();
        }

        public Students getById(int id)
        {
            return _student.getById(id);
        }
        public IActionResult Index()
        {

            //var students = new List<Students>
            //{
            //    new Students {Id = 1, Name = "Abc", BatchCode = "2307C1" },
            //    new Students {Id = 2, Name = "Xyz", BatchCode = "2406C2" },
            //    new Students {Id = 3, Name = "Mno", BatchCode = "2307C2" },
            //    new Students {Id = 4, Name = "Pqr", BatchCode = "2307B2" },
            //};

            //ViewData["myStudents"] = students;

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
