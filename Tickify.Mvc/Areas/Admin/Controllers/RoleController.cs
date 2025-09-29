using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Tickify.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]
public class RoleController(RoleManager<ApplicationRole> roleManager) : Controller
{
	private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

	public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
	{
		var roles = await _roleManager.Roles.ToListAsync(cancellationToken);
		return View(roles);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> SetDefault(string roleId, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrEmpty(roleId))
		{
			TempData["error"] = "Invalid role selected.";
			return RedirectToAction(nameof(Index));
		}

		var roles = await _roleManager.Roles.ToListAsync(cancellationToken);
		var targetRole = roles.FirstOrDefault(r => r.Id == roleId);

		if (targetRole == null)
		{
			TempData["error"] = "Role not found.";
			return RedirectToAction(nameof(Index));
		}

		foreach (var role in roles)
		{
			bool shouldBeDefault = role.Id == roleId;
			if (role.IsDefault != shouldBeDefault)
			{
				role.IsDefault = shouldBeDefault;
				await _roleManager.UpdateAsync(role);
			}
		}


		TempData["success"] = $"'{targetRole.Name}' has been set as the default role!";
		return RedirectToAction(nameof(Index));
	}

	[HttpGet]
	public async Task<IActionResult> Edit(string? id, CancellationToken cancellationToken = default)
	{
		if (id == null)
			return View(new ApplicationRole());

		var result = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
		return View(result);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Save(ApplicationRole item, CancellationToken cancellationToken = default)
	{
		if (!ModelState.IsValid)
		{
			return View(nameof(Edit), item);
		}

		if (string.IsNullOrEmpty(item.Id))
		{
			if (await _roleManager.RoleExistsAsync(item.Name))
			{
				ModelState.AddModelError("", "Role already exists.");
				return View(nameof(Edit), item);
			}

			await _roleManager.CreateAsync(item);
			TempData["success"] = "Role has been created successfully!";
		}
		else
		{
			await _roleManager.UpdateAsync(item);
			TempData["success"] = "Role has been updated successfully!";
		}

		return RedirectToAction(nameof(Index));
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
	{
		var role = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
		if (role == null)
			return Json(new { success = false, message = "Role not found." });

		var result = await _roleManager.DeleteAsync(role);

		if (result.Succeeded)
			return Json(new { success = true, message = "Role deleted successfully." });

		return Json(new { success = false, message = "Error while deleting the role." });
	}
}
