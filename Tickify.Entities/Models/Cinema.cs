namespace Tickify.Entities.Models;

public class Cinema : BaseEntity
{
	//public int Id { get; set; }
	public string Name { get; set; }
	public string Logo { get; set; }
	public string Description { get; set; }
	public string Location { get; set; }   

	public List<Movie> Movies { get; set; } = [];

}
