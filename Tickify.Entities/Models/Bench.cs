using System.ComponentModel.DataAnnotations.Schema;

namespace Tickify.Entities.Models;
public class Bench : BaseEntity
{

	[Required]
	[Display(Name = "Bench Class")]
	public int BenchClass { get; set; }

	[Display(Name = "Booked Chairs")]
	public int BookChairs { get; set; }

	[Required]
	[Display(Name = "Total Chairs")]
	public int TotalChairs { get; set; } = 20;

	[Required]
	[Display(Name = "Hall")]
	public int HallId { get; set; }

	[ValidateNever]
	public Hall Hall { get; set; }

	[Required]
	[Display(Name = "Price Factor")]
	public decimal PriceFactor { get; set; }

	[NotMapped]
	[Display(Name = "Extra Percentage")]
	public decimal ExtraPercentage => (PriceFactor - 1) * 100;

	[NotMapped]
	public bool IsFull => BookChairs >= TotalChairs;
}
