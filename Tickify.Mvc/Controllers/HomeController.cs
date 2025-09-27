using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Tickify.Mvc.Controllers
{
    public class HomeController(IUnitIfWork unitIfWork) : Controller
    {
		private readonly IUnitIfWork _unitIfWork = unitIfWork;

		public async Task<IActionResult> Index()
		{
			var vm = new HomeVm
			{
				Movies = await _unitIfWork.Movie.GetAllAsync(),
				Actors = await _unitIfWork.Actor.GetAllAsync(),
				Producers = await _unitIfWork.Producer.GetAllAsync(),
				Cinemas = await _unitIfWork.Cinema.GetAllAsync()
			};
			return View(vm);
		}

		public IActionResult NotFound() => View();
		

	}
}
