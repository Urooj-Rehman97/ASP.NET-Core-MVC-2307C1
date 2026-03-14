using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class Category : Controller
    {

         StdDbContext mydb=new StdDbContext();

        public IActionResult Index()
        {
            return View(mydb.Cats.ToList());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Cat aa)
        {
            if (ModelState.IsValid)
            {
                mydb.Cats.Add(aa);
                mydb.SaveChanges();
            }
            return View();
        }




        [HttpGet]
        public IActionResult Update(int Id)
        {
            var abc = mydb.Cats.Find(Id);
            return View(abc);
        }
        [HttpPost]
        public IActionResult Update(Cat aa)
        {
            if (ModelState.IsValid)
            {
                mydb.Update(aa);
                mydb.SaveChanges();
            }
            return View(Index);
        }
        [HttpGet]
        public IActionResult Delete(int Id)
        {
            var abc = mydb.Cats.Find(Id);
            return View(abc);
        }

        [HttpPost]
        public IActionResult Delete(Cat abc)
        {
            if (ModelState.IsValid)
            {
                mydb.Remove(abc);
                mydb.SaveChanges();
            }
            return View(Index);
        }


    }
}
