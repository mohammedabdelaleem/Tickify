
namespace Tickify.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
//[Authorize(Roles = DefaultRoles.Admin)]

public class MovieController(
	IUnitIfWork unitIfWork,
	ICountryService countryService,
	IFileService fileService) : Controller
{
	private readonly IUnitIfWork _unitIfWork = unitIfWork;
	private readonly ICountryService _countryService = countryService;
	private readonly IFileService _fileService = fileService;

	[HttpGet]
	public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
	{
		//var result = await _unitIfWork.Movie.GetAllAsync(include: "Producer,Cinema,Actors_Movies", cancellationToken: cancellationToken);

		var result = await _unitIfWork.Movie.GetAllAsync(
	include: q => q.Include(m => m.Producer)
				   .Include(m => m.Cinema)
				   .Include(m => m.Actors_Movies)
					   .ThenInclude(am => am.Actor),
	cancellationToken: cancellationToken
);

		return View(result);
	}

	[HttpGet]
	public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken = default)
	{
		ViewBag.Countries = await _countryService.GetAllAsync(cancellationToken: cancellationToken);
		if (id == null)
			return View(new Movie());

		else
		{
			var result = await _unitIfWork.Movie.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);
			return View(result);
		}

	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(Movie Movie, IFormFile? file, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
		{
			ViewBag.Countries = await _countryService.GetAllAsync(cancellationToken: cancellationToken);
			return View(nameof(Edit), Movie);
		}

		else
		{
			if (Movie.Id == 0)
			{
				if (file != null)
				{
					Movie.ImagePath = await _fileService.UploadImageAsync(file, "Movies", Movie.ImagePath, cancellationToken);

				}
				else
				{
					Movie.ImagePath = "x.png";
				}
				TempData["success"] = "Item Has Created Successfuly";
			}
			else
			{
				if (file != null)
				{
					Movie.ImagePath = await _fileService.UploadImageAsync(file, "Movies", Movie.ImagePath, cancellationToken);
				}
				else
				{
					Movie.ImagePath = await _unitIfWork.Movie.GetImageFileAsync(Movie.Id, cancellationToken);
				}
				TempData["success"] = "Item Has Updated Successfuly";
			}

			await _unitIfWork.Movie.SaveAsync(Movie, cancellationToken: cancellationToken);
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
		var item = await _unitIfWork.Movie.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);
		bool successed = _unitIfWork.Movie.Remove(item);
		await _unitIfWork.CompleteAsync();

		if (successed)

			return Json(new { success = true, message = "Item Deleted Successfully" });


		return Json(new { success = false, message = "Error While Deleting The Item" });

	}

}
