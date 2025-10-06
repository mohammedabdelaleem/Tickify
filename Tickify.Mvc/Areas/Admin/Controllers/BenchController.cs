namespace Tickify.Mvc.Areas.Admin.Controllers
{
	[Area(DefaultRoles.Admin)]
	[Authorize(Roles = DefaultRoles.Admin)]
	public class BenchController(IUnitIfWork unitIfWork) : Controller
	{
		private readonly IUnitIfWork _unitIfWork = unitIfWork;

		public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
		{
			var benches = await _unitIfWork.Bench.GetAllAsync(
				include: q => q.Include(b => b.Hall).ThenInclude(h => h.Cinema),
				cancellationToken: cancellationToken
			);

			return View(benches);
		}

		
		[HttpGet]
		public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken = default)
		{
			var halls = (await _unitIfWork.Hall.GetAllAsync(include: q=>q.Include(x=>x.Cinema),cancellationToken: cancellationToken))
				.Select(x => new SelectListItem
				{
					Text = $"{x.Name} - {x.Cinema?.Name}",
					Value = x.Id.ToString()
				});

			BenchHallVm model;

			if (id == null)
			{
				model = new BenchHallVm
				{
					Bench = new Bench(),
					Halls = halls
				};

				return View(model);
			}

			var benchDb = await _unitIfWork.Bench.GetAsync(
				x => x.Id == id,
				include: q => q.Include(b => b.Hall).ThenInclude(h => h.Cinema),
				cancellationToken: cancellationToken
			);

			if (benchDb == null)
				return View("NotFound");

			model = new BenchHallVm
			{
				Bench = benchDb,
				Halls = halls.Select(x =>
				{
					x.Selected = x.Value == benchDb.HallId.ToString();
					return x;
				}).ToList()
			};

			return View(model);
		}

		
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Save(BenchHallVm model, CancellationToken cancellationToken = default)
		{
			if (!ModelState.IsValid)
			{
				model.Halls = (await _unitIfWork.Hall.GetAllAsync(cancellationToken: cancellationToken))
					.Select(x => new SelectListItem
					{
						Text = $"{x.Name} - {x.Cinema?.Name}",
						Value = x.Id.ToString()
					});

				return View(nameof(Edit), model);
			}

			if (model.Bench.Id == 0)
			{
				var newBench = new Bench
				{
					BenchClass = model.Bench.BenchClass,
					TotalChairs = model.Bench.TotalChairs,
					PriceFactor = (model.Bench.PriceFactor / 100) + 1,
					HallId = model.Bench.HallId
				};

				await _unitIfWork.Bench.SaveAsync(newBench, User.GetUserId(), cancellationToken);
				TempData["success"] = "Bench has been created successfully!";
			}
			else
			{
				var targetBenchDb = await _unitIfWork.Bench.GetAsync(
					x => x.Id == model.Bench.Id,
					cancellationToken: cancellationToken
				);

				if (targetBenchDb == null)
				{
					TempData["error"] = "Bench not found.";
					return RedirectToAction(nameof(Index));
				}

				#region 20% into 1.2
				// hadle price factor 
				// (1.2 - 1) * 100 = 20

				// (x - 1) * 100 = 20
				// 20 / 100 + 1 = 0.2 + 1 = 1.2 
				#endregion

				targetBenchDb.BenchClass = model.Bench.BenchClass;
				targetBenchDb.TotalChairs = model.Bench.TotalChairs;
				targetBenchDb.PriceFactor = (model.Bench.PriceFactor / 100) + 1;

				targetBenchDb.HallId = model.Bench.HallId;

				await _unitIfWork.Bench.SaveAsync(targetBenchDb, User.GetUserId(), cancellationToken);
				TempData["success"] = "Bench has been updated successfully!";
			}

			await _unitIfWork.CompleteAsync(cancellationToken);
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
		{
			var benchDb = await _unitIfWork.Bench.GetAsync(x => x.Id == id, cancellationToken: cancellationToken);

			if (benchDb == null)
				return Json(new { success = false, message = "Bench not found." });

			var result = _unitIfWork.Bench.Remove(benchDb);
			await _unitIfWork.CompleteAsync(cancellationToken);

			if (result)
				return Json(new { success = true, message = "Bench deleted successfully." });

			return Json(new { success = false, message = "Error while deleting the Bench." });
		}
	}
}
