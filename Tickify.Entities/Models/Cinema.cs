using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Tickify.Entities.Models;

public class Cinema : BaseEntity
{
	//public int Id { get; set; }

	[Required]
	public string Name { get; set; }

	[Required]
	[Display(Name = "Image")]
	[ValidateNever]
	public string ImagePath { get; set; }

	[Required]
	public string Description { get; set; }

	[Required]
	public string Location { get; set; }

	[ValidateNever]
	public List<Movie> Movies { get; set; } = [];

	[ValidateNever]
	public List<Hall> Halls { get; set; } = [];

}
