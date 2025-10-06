namespace Tickify.Entities.Models;
public class Hall : BaseEntity
{
	public string Name { get; set; } = string.Empty;

	[Display(Name = "Cinema")]
	public int CinemaId { get; set; }
	[ValidateNever]
	public Cinema Cinema { get; set; }

	public ICollection<Bench> Benches { get; set; } = [];
}
