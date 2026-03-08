using Microsoft.AspNetCore.Mvc;

namespace JobFinder.MVC.Controllers
{
    public class JobController : Controller
    {
        public IActionResult List()
        {
            return View();
        }

        public IActionResult Detail() { 
            return View();
        }
    }
}
