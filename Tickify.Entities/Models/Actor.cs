
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Tickify.Entities.Models;

public class Actor : BaseEntity
{
	//public int Id { get; set; }

	//[Required]
	//[Display(Name ="Full Name")]
	//public string Name { get; set; }

	[Required]
	[Display(Name = "Biography")]
	public string Bio { get; set; }

	[Display(Name = "Image")]
	[ValidateNever]
	public string ImagePath { get; set; }

	[Required]
	[Display(Name = "Country")]
	public int CountryId { get; set; }

	[ValidateNever]
	public Country Country { get; set; }


	[ValidateNever]
	public List<Actor_Movie> Actors_Movies { get; set; } = [];
}
