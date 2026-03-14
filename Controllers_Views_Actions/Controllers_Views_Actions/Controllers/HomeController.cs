using Microsoft.AspNetCore.Mvc;

namespace Controllers_Views_Actions.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
        //public string data()
        //{
        //    return "Hello";
        //}
    }
}
