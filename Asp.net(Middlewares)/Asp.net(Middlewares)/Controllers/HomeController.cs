using Microsoft.AspNetCore.Mvc;

namespace Asp.net_Middlewares_.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
