namespace Tickify.Entities.Models;

public class ShoppingCartItem
{
	public int MovieId { get; set; }
	public string MovieName { get; set; }
	public string IamgeName { get; set; }
	public int BenchClass { get; set; }
	public decimal PriceFactor { get; set; }
	public decimal FinalPrice { get; set; }

	public int Quantity { get; set; } = 1; // number of tickets
	public decimal Price { get; set; }
	public decimal Total { get; set; }

}
