

namespace Tickify.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]
public class CinemaController(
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
		var result = await _unitIfWork.Cinema.GetAllAsync(cancellationToken: cancellationToken);
		return View(result);
	}

	[HttpGet]
	public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken = default)
	{
		ViewBag.Countries = await _countryService.GetAllAsync(cancellationToken: cancellationToken);
		if (id == null)
			return View(new Cinema());

		else
		{
			var result = await _unitIfWork.Cinema.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);
			return View(result);
		}

	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(Cinema item, IFormFile? file, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
		{
			ViewBag.Countries = await _countryService.GetAllAsync(cancellationToken: cancellationToken);
			return View(nameof(Edit), item);
		}

		else
		{
			if (item.Id == 0)
			{
				if (file != null)
				{
					item.ImagePath = await _fileService.UploadImageAsync(file, "Cinemas", item.ImagePath, cancellationToken);

				}
				else
				{
					item.ImagePath = "x.png";
				}
				TempData["success"] = "Item Has Created Successfuly";
			}
			else
			{
				if (file != null)
				{
					item.ImagePath = await _fileService.UploadImageAsync(file, "Cinemas", item.ImagePath, cancellationToken);
				}
				else
				{
					item.ImagePath = await _unitIfWork.Cinema.GetImageFileAsync(item.Id, cancellationToken);
				}
				TempData["success"] = "Item Has Updated Successfuly";
			}

			await _unitIfWork.Cinema.SaveAsync(item,User.Identity.Name, cancellationToken: cancellationToken);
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
		var item = await _unitIfWork.Cinema.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

		string filename = await _unitIfWork.Cinema.GetImageFileAsync(item.Id, cancellationToken);
		if (filename != "x.png")
			_fileService.DeleteImage("Cinemas", filename);


		bool successed = _unitIfWork.Cinema.Remove(item);
		await _unitIfWork.CompleteAsync();
		if (successed)

			return Json(new { success = true, message = "Item Deleted Successfully" });


		return Json(new { success = false, message = "Error While Deleting The Item" });

	}

}
