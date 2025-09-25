using Microsoft.AspNetCore.Mvc.Rendering;

namespace Tickify.Entities.ViewModels;
public class MovieVm
{
	public Movie Movie { get; set; }
	public IEnumerable<Actor> Actors { get; set; } = [];
	public IEnumerable<SimpleEntity> Producers { get; set; } = [];
	public IEnumerable<SimpleEntity> Cinemas { get; set; } = [];
	public List<SelectListItem> Categories { get; set; } = [];

	
}
