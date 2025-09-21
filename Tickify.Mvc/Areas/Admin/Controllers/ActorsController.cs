


namespace Tickify.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]

public class ActorsController : Controller
{
	public IActionResult Index()
	{
		return View();
	}
}
