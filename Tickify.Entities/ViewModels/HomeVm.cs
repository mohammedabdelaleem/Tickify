namespace Tickify.Entities.ViewModels;

public class HomeVm
{
	public List<Movie> Movies { get; set; } = [];
	public List<Actor> Actors { get; set; } = [];
	public List<Producer> Producers { get; set; } = [];
	public List<Cinema> Cinemas { get; set; } = [];
}
