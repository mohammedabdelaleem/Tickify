using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Tickify.Mvc.Controllers
{
    public class HomeController(AppDbContext context) : Controller
    {
		private readonly AppDbContext _context = context;

		public IActionResult Index()
		{
			var vm = new HomeVm
			{
				Movies = _context.Movies.ToList(),
				Actors = _context.Actors.ToList(),
				Producers = _context.Producers.ToList(),
				Cinemas = _context.Cinemas.ToList()
			};
			return View(vm);
		}

		public IActionResult NotFound() => View();
		

	}
}
