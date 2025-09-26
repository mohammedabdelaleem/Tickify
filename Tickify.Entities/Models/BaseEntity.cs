namespace Tickify.Entities.Models;
public	abstract class BaseEntity
{
	public int Id { get; set; }

	//[Required]
	//public string Name { get; set; } = string.Empty;

	public string CreatedBy { get; set; } = "admin";
	public string? UpdateddBy { get; set; }

	public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
	public DateTime? UpdatedDate { get; set; }

}
