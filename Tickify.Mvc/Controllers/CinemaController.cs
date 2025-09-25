using Microsoft.AspNetCore.Mvc;

namespace Tickify.Mvc.Controllers;

public class CinemaController(IUnitIfWork unitIfWork) : Controller
{
	private readonly IUnitIfWork _unitIfWork = unitIfWork;

	public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
	{
		var result = await _unitIfWork.Cinema.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);
		return View(result);
	}
}