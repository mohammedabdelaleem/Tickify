using Microsoft.AspNetCore.Mvc;

namespace Tickify.Mvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

     
    }
}
