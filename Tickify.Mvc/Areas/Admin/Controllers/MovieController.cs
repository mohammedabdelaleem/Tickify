
using Microsoft.AspNetCore.Mvc.Rendering;
using Tickify.Entities.Enums;
using Tickify.Entities.Models;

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

	private async Task PopulateDropdowns(Movie? movie = null, CancellationToken cancellationToken = default)
	{
		var cinemas = await _unitIfWork.Cinema.GetAllInShortAsync(cancellationToken: cancellationToken);
		var producers = await _unitIfWork.Producer.GetAllInShortAsync(cancellationToken: cancellationToken);
		var actors = await _unitIfWork.Actor.GetAllAsync(cancellationToken: cancellationToken);

		ViewBag.Cinemas = cinemas;
		ViewBag.Producers = producers;

		// Keep the full actor list (used to render options). You can also store a SelectList if you prefer.
		ViewBag.Actors = actors;

		// Categories as SelectListItems
		ViewBag.Categories = Enum.GetValues(typeof(MovieCategory))
								 .Cast<MovieCategory>()
								 .Select(c => new SelectListItem
								 {
									 Value = ((int)c).ToString(),
									 Text = c.ToString(),
									 Selected = movie != null && movie.Category == c
								 })
								 .ToList();
	}

	[HttpGet]
	public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken = default)
	{
		if (id == null)
		{
			await PopulateDropdowns(cancellationToken: cancellationToken);
			return View(new Movie());
		}

		var movie = await _unitIfWork.Movie.GetAsync(
			m => m.Id == id,
			include: q => q.Include(m => m.Actors_Movies).ThenInclude(am => am.Actor),
			cancellationToken: cancellationToken);

		if (movie == null) return NotFound();

		await PopulateDropdowns(movie, cancellationToken);
		return View(movie);
	}



	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(Movie movie, int[] SelectedActors, IFormFile? file, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
		{
			await PopulateDropdowns(movie, cancellationToken);
			return View("Edit", movie);
		}

		// Handle image
		if (file != null)
		{
			movie.ImagePath = await _fileService.UploadImageAsync(file, "Movies", movie.ImagePath, cancellationToken);
		}
		else if (movie.Id != 0)
		{
			movie.ImagePath = await _unitIfWork.Movie.GetImageFileAsync(movie.Id, cancellationToken);
		}
		else
		{
			movie.ImagePath = "x.png";
		}

		// Handle many-to-many Actors
		movie.Actors_Movies = SelectedActors.Select(aid => new Actor_Movie
		{
			ActorId = aid,
			MovieId = movie.Id
		}).ToList();

		TempData["success"] = movie.Id == 0
			? "Movie has been created successfully!"
			: "Movie has been updated successfully!";

		await _unitIfWork.Movie.SaveAsync(movie, cancellationToken: cancellationToken);
		await _unitIfWork.CompleteAsync(cancellationToken);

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
