using System.ComponentModel.DataAnnotations.Schema;

namespace Tickify.Entities.Models;
public class Bench : BaseEntity
{
	public int BenchClass { get; set; }   // 1, 2, 3 ...  number
	public int BookChairs { get; set; } = 1;
	public int TotalChairs { get; set; } = 20;

	public int HallId { get; set; }
	[ValidateNever]
	public Hall Hall { get; set; }

	// Pricing factor (e.g. 1.2 = 20% more, 1.1 = 10% more, 1.0 = normal)
	public decimal PriceFactor { get; set; }

	[NotMapped]
	public decimal ExtraPercentage => (PriceFactor -1 ) * 100;

	[NotMapped]
	public bool IsFull => BookChairs == TotalChairs;
}
