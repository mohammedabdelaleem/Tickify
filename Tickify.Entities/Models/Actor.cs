
namespace Tickify.Entities.Models;

public class Actor : BaseEntity
{
	//public int Id { get; set; }

	[Required]
	[Display(Name ="Full Name")]
	public string FullName { get; set; }

	[Required]
	[Display(Name = "Biography")]
	public string Bio { get; set; }

	[Required]
	[Display(Name = "Image")]
	public string ImagePath { get; set; }

	[Required]
	[Display(Name = "Country")]
	public int CountryId { get; set; }
	public Country Country { get; set; }

	public List<Actor_Movie> Actors_Movies { get; set; } = [];
}
