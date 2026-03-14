using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StronglyTypedView.Models;
using System.Collections.Generic;

namespace StronglyTypedView.Controllers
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
            //Employee obj = new Employee()
            //{
            //    EmpId = 1,
            //    EmpName = "Abc",
            //    Designation = "Manager",
            //    Salary = 50000

            //};
            var Employee = new Employee();

            new Employee { EmpId = 1, EmpName = "Haris", Designation = "Admin", Salary = 40000 };
            new Employee { EmpId = 2, EmpName = "Faran", Designation = "Manager", Salary = 100000 };
            new Employee { EmpId = 3, EmpName = "Meraj", Designation = "Admin", Salary = 60000 };
            new Employee { EmpId = 4, EmpName = "Ebad", Designation = "Freelancer", Salary = 40000 };
            return View(Employee);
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
