namespace Tickify.Mvc.Controllers;

public class ProducerController(IUnitIfWork unitIfWork) : Controller
{
	private readonly IUnitIfWork _unitIfWork = unitIfWork;

	public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
	{
		var result = await _unitIfWork.Producer.GetAsync(x => x.Id == id, include: q=>q.Include(x=>x.Country), cancellationToken: cancellationToken);
		return View(result);
	}
}
