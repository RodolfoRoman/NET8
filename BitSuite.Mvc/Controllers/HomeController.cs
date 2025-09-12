using Microsoft.AspNetCore.Mvc;

namespace BitSuite.Mvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
