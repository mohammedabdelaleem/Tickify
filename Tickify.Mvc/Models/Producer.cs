namespace Tickify.Mvc.Models;

public class Producer
{
	public int Id { get; set; }
	public string FullName { get; set; }
	public string Bio { get; set; }
	public string ImagePath { get; set; }

	[ForeignKey(nameof(Country))]
	public int CountryId { get; set; }
	public Country Country { get; set; }
}
