namespace Tickify.Entities.Models;

public class Actor
{
	public int Id { get; set; }
	public string FullName { get; set; }
	public string Bio { get; set; }
	public string ImagePath { get; set; }

	public int CountryId { get; set; }
	public Country Country { get; set; }

	public List<Actor_Movie> Actors_Movies { get; set; } = [];
}
