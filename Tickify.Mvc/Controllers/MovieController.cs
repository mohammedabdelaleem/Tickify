using Microsoft.AspNetCore.Mvc;

namespace Tickify.Mvc.Controllers;
public class MovieController(IUnitIfWork unitIfWork) : Controller
{
	private readonly IUnitIfWork _unitIfWork = unitIfWork;

	public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
	{
		var result = await _unitIfWork.Movie.GetAsync(x => x.Id == id,
			include: q=>q.Include(x=>x.Producer)
			.Include(x=>x.Cinema)
			.Include(x=>x.Actors_Movies)
				.ThenInclude(am => am.Actor),
			cancellationToken: cancellationToken);
		return View(result);
	}


	[HttpGet]
	public async Task<IActionResult> Search(string searchedKey, CancellationToken cancellationToken = default)
	{
		var result = await _unitIfWork.Movie.GetAllAsync(
			predicate: x => string.IsNullOrEmpty( searchedKey) || x.Name.Contains(searchedKey) || x.Description.Contains(searchedKey),
			include: q => q.Include(m => m.Producer)
						   .Include(m => m.Cinema)
						   .Include(m => m.Actors_Movies)
							   .ThenInclude(am => am.Actor),
			cancellationToken: cancellationToken
		);

		return PartialView("~/Views/Shared/_MovieListPartial.cshtml", result);
	}


}
