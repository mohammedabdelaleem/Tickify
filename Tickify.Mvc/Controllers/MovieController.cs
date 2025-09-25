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
}
