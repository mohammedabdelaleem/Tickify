using Microsoft.AspNetCore.Mvc.Rendering;

namespace Tickify.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles =DefaultRoles.Admin)]
public class HallController(IUnitIfWork unitIfWork) : Controller
{
	private readonly IUnitIfWork _unitIfWork = unitIfWork;

	public async Task<IActionResult> Index(CancellationToken cancellationToken=default)
	{
		var halls = 
				await _unitIfWork.Hall.GetAllAsync(include:q=>q.Include(x=>x.Cinema)
				,cancellationToken: cancellationToken);

		return View(halls);
	}

	[HttpGet]
	public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken = default)
	{
		// Always await before Select
		var cinemas = (await _unitIfWork.Cinema.GetAllInShortAsync(cancellationToken: cancellationToken))
			.Select(x => new SelectListItem
			{
				Text = x.Name,
				Value = x.Id.ToString()
			});

		HallCinemasVm model;

		if (id == null)
		{
			model = new HallCinemasVm()
			{
				Hall = new Hall(),
				Cinemas = cinemas
			};

			return View(model);
		}

	
		var hallDb = await _unitIfWork.Hall.GetAsync(
			x => x.Id == id,
			include: q => q.Include(x => x.Cinema),
			cancellationToken: cancellationToken
		);

		if (hallDb == null)
			return View("NotFound");

		
		model = new HallCinemasVm()
		{
			Hall = hallDb,
			Cinemas = cinemas.Select(x =>
			{
				x.Selected = x.Value == hallDb.CinemaId.ToString();
				return x;
			}).ToList()
		};

		return View(model);
	}


	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(HallCinemasVm model, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
		{
			// You must await before Select
			model.Cinemas = (await _unitIfWork.Cinema.GetAllInShortAsync(cancellationToken:cancellationToken))
				.Select(x => new SelectListItem
				{
					Text = x.Name,
					Value = x.Id.ToString()
				});

			return View(nameof(Edit), model);
		}

		if (model.Hall.Id == 0)
		{
			var newHall = new Hall
			{
				Name = model.Hall.Name,
				CinemaId = model.Hall.CinemaId
			};

			await _unitIfWork.Hall.SaveAsync(newHall, User.GetUserId(), cancellationToken);
			TempData["success"] = "Hall has been created successfully!";
		}
		else
		{
			var targetHallDb = await _unitIfWork.Hall.GetAsync(
				x => x.Id == model.Hall.Id,
				cancellationToken: cancellationToken
			);

			if (targetHallDb == null)
			{
				TempData["error"] = "Hall not found.";
				return RedirectToAction(nameof(Index));
			}

			targetHallDb.Name = model.Hall.Name;
			targetHallDb.CinemaId = model.Hall.CinemaId;

			await _unitIfWork.Hall.SaveAsync(targetHallDb, User.GetUserId(), cancellationToken);
			TempData["success"] = "Hall has been updated successfully!";
		}

		await _unitIfWork.CompleteAsync(cancellationToken);
		return RedirectToAction(nameof(Index));
	}




	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
	{
		var hallDb = await _unitIfWork.Hall.GetAsync(x => x.Id == id,cancellationToken: cancellationToken); 
		
		if (hallDb == null)
			return Json(new { success = false, message = "Hall not found." });

		var result = _unitIfWork.Hall.Remove(hallDb);
		await _unitIfWork.CompleteAsync(cancellationToken);

		if (result)
			return Json(new { success = true, message = "Hall deleted successfully." });

		return Json(new { success = false, message = "Error while deleting the Hall." });
	}
}
