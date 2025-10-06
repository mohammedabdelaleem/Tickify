using Microsoft.AspNetCore.Mvc.Rendering;


namespace Tickify.Entities.ViewModels;
public class HallCinemasVm
{
	public Hall Hall { get; set; }
	[ValidateNever]
	public IEnumerable<SelectListItem>	Cinemas { get; set; } = [];
}
