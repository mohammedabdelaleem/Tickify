


namespace Tickify.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]

public class ActorController(
	IUnitIfWork unitIfWork,
	ICountryService countryService,
	IFileService fileService,
	IActorsMoviesService actorsMoviesService) : Controller
{
	private readonly IUnitIfWork _unitIfWork = unitIfWork;
	private readonly ICountryService _countryService = countryService;
	private readonly IFileService _fileService = fileService;
	private readonly IActorsMoviesService _actorsMoviesService = actorsMoviesService;

	[HttpGet]
	public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
	{
		var result = await _unitIfWork.Actor.GetAllAsync(include: q=>q.Include(x=>x.Country)
			,cancellationToken: cancellationToken);
		return View(result);
	}

	[HttpGet]
	public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken=default)
	{
		ViewBag.Countries = await _countryService.GetAllAsync(cancellationToken: cancellationToken);
		if(id == null) 
			return View(new Actor());

		else
		{
			var result = await _unitIfWork.Actor.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);
			return View(result);
		}

	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(Actor actor, IFormFile? file, CancellationToken cancellationToken=default)
	{
		if (!ModelState.IsValid)
		{
			ViewBag.Countries = await _countryService.GetAllAsync(cancellationToken: cancellationToken);
			return View(nameof(Edit),actor);
		}

		else
		{
			if (actor.Id == 0)
			{
				if (file != null)
				{
					actor.ImagePath = await _fileService.UploadImageAsync(file, "Actors", actor.ImagePath, cancellationToken);

				}
				else
				{
					actor.ImagePath = "x.png";
				}
				TempData["success"] = "Item Has Created Successfuly";
			}
			else
			{
				if (file != null)
				{
					actor.ImagePath = await _fileService.UploadImageAsync(file, "Actors", actor.ImagePath, cancellationToken);
				}
				else
				{
					actor.ImagePath = await _unitIfWork.Actor.GetImageFileAsync(actor.Id, cancellationToken);
				}
				TempData["success"] = "Item Has Updated Successfuly";
			}

			await _unitIfWork.Actor.SaveAsync(actor,User.Identity.Name, cancellationToken: cancellationToken);
			await _unitIfWork.CompleteAsync(cancellationToken);
		}

		return RedirectToAction(nameof(Index));
	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	#region Don't forget
	/* 
 * Don't forget
	  <form id="deleteForm">
		   ====>  @Html.AntiForgeryToken()
	  </form>
*/
	#endregion
	public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
	{
		var item = await _unitIfWork.Actor.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);
	
		var actorMovies = await _actorsMoviesService.GetAllActorsMoviesAsync(actorId: item.Id, cancellationToken: cancellationToken);
		bool lstRemoved = await _actorsMoviesService.RemoveRange(actorMovies, cancellationToken);

		string filename =  await _unitIfWork.Actor.GetImageFileAsync(item.Id, cancellationToken);
		if(filename != "x.png")
			 _fileService.DeleteImage("Actors", filename);
			

		bool actorRemoved =  _unitIfWork.Actor.Remove(item);
		await _unitIfWork.CompleteAsync();

		if (actorRemoved && lstRemoved)

			return Json(new { success = true, message = "Item Deleted Successfully" });


		return Json(new { success = false, message = "Error While Deleting The Item" });

	}

}
