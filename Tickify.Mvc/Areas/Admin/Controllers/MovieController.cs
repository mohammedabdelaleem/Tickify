
using Microsoft.AspNetCore.Mvc.Rendering;
using Tickify.Entities.Enums;

namespace Tickify.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]

public class MovieController(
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


	private async Task<MovieVm> PopulateDropdowns(Movie? movie = null, CancellationToken cancellationToken = default)
	{

		MovieVm model = new MovieVm
		{
			Movie = movie ?? new Movie(),
			Actors = await _unitIfWork.Actor.GetAllAsync(cancellationToken: cancellationToken),
			Categories = Enum.GetValues(typeof(MovieCategory))
								 .Cast<MovieCategory>()
								 .Select(c => new SelectListItem
								 {
									 Value = ((int)c).ToString(),
									 Text = c.ToString(),
									 Selected = movie != null && movie.Category == c
								 })
								 .ToList(),
			Cinemas = await _unitIfWork.Cinema.GetAllInShortAsync(cancellationToken: cancellationToken),
			Producers = await _unitIfWork.Producer.GetAllInShortAsync(cancellationToken: cancellationToken),

		};

		return model;
	}

	[HttpGet]
	public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken = default)
	{
		MovieVm model = null;

		if (id == null)
		{
			model = await PopulateDropdowns(cancellationToken: cancellationToken);
			//model.Movie = new Movie();

			return View(model);
		}

		var movie = await _unitIfWork.Movie.GetAsync(
			m => m.Id == id,
			include: q => q.Include(m => m.Actors_Movies).ThenInclude(am => am.Actor),
			cancellationToken: cancellationToken);

		if (movie == null) return View("NotFound");

		model = await PopulateDropdowns(movie, cancellationToken);
		//model.Movie = movie;
		return View(model);
	}



	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(Movie movie, int[] SelectedActors, IFormFile? file, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
		{
			MovieVm model = await PopulateDropdowns(movie, cancellationToken);
			model.Movie = movie;

			return View("Edit", model);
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


		TempData["success"] = movie.Id == 0
			? "Movie has been created successfully!"
			: "Movie has been updated successfully!";

		await _unitIfWork.Movie.SaveAsync(movie, User.Identity.Name, cancellationToken: cancellationToken);
		await _unitIfWork.CompleteAsync(cancellationToken); // now we have movie id if new movie

		// Handle many-to-many Actors
		var actorsMoviesSelectes = SelectedActors.Select(aid => new Actor_Movie
		{
			ActorId = aid,
			MovieId = movie.Id
		}).ToList();


		await _actorsMoviesService.SaveAsync(actorsMoviesSelectes, movie.Id, cancellationToken: cancellationToken);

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
		var item = await _unitIfWork.Movie
				.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

		await _actorsMoviesService.RemoveAllActorsForMovieId(id, cancellationToken: cancellationToken);

		// remove the image(s)

		string filename = await _unitIfWork.Movie.GetImageFileAsync(item.Id, cancellationToken);
		if (filename != "x.png")
			_fileService.DeleteImage("Movies", filename);



		bool successed = _unitIfWork.Movie.Remove(item);
		await _unitIfWork.CompleteAsync();

		if (successed)

			return Json(new { success = true, message = "Item Deleted Successfully" });


		return Json(new { success = false, message = "Error While Deleting The Item" });

	}

}
