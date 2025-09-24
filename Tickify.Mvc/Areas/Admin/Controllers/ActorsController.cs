namespace Tickify.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
//[Authorize(Roles = DefaultRoles.Admin)]

public class ActorsController(IUnitIfWork unitIfWork) : Controller
{
	private readonly IUnitIfWork _unitIfWork = unitIfWork;


	public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
	{
		var result = await _unitIfWork.Actor.GetAllAsync(cancellationToken: cancellationToken);
		return View(result);
	}





}
