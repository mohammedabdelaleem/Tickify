namespace Tickify.Entities.ViewModels;

public class HomeVm
{
	public IEnumerable<Movie> Movies { get; set; } = [];
	public IEnumerable<Actor> Actors { get; set; } = [];
	public IEnumerable<Producer> Producers { get; set; } = [];
	public IEnumerable<Cinema> Cinemas { get; set; } = [];
}
