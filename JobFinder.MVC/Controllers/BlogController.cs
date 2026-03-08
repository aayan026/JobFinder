using Microsoft.AspNetCore.Mvc;

namespace JobFinder.MVC.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Details()
        {
            return View();
        }
        public IActionResult Blog()
        {
            return View();
        }

    }
}
