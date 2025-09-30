using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Tickify.Entities.Enums; // circular ref

namespace Tickify.Entities.Models;

public class Movie : BaseEntity
{
	//public int Id { get; set; }

	[Required]
	public string Name { get; set; }

	[Required]
	public string Description { get; set; }

	[Required]
	[Display(Name = "Start Date")]
	[DataType(DataType.DateTime)]
	public DateTime StartDate { get; set; }

	[Required]
	[Display(Name = "End Date")]
	[DataType(DataType.DateTime)]
	public DateTime EndDate { get; set; }

	[Required]
	public decimal Price { get; set; }

	[Required]
	public MovieCategory Category { get; set; }

	[Display(Name = "Image")]
	[ValidateNever]
	public string ImagePath { get; set; }

	[Required]
	[Display(Name = "Producer")]
	public int ProducerId { get; set; }


	[ValidateNever]
	public Producer Producer { get; set; }

	[Required]
	[Display(Name = "Cinema")]
	public int CinemaId { get; set; }


	[ValidateNever]
	public Cinema Cinema { get; set; }

	[ValidateNever]
	public List<Actor_Movie> Actors_Movies { get; set; } = [];
	public virtual ICollection<SalesInvoiceItem> SalesInvoiceItems { get; set; } = [];


}
