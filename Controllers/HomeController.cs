// Controllers/HomeController.cs
using Microsoft.AspNetCore.Mvc;

namespace CMCS.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(); // Returns the login simulator page
        }
    }
}