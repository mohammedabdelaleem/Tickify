namespace Tickify.Entities.Models;
public class Bench : BaseEntity
{
	public int Number { get; set; }   // 1, 2, 3 ... row number
	public int HallId { get; set; }
	[ValidateNever]
	public Hall Hall { get; set; }

	// Pricing factor (e.g. 1.2 = 20% more, 1.1 = 10% more, 1.0 = normal)
	public decimal PriceFactor { get; set; }
}
