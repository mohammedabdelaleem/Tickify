
namespace Tickify.Entities.Models;
public class ApplicationRole : IdentityRole
{
	public ApplicationRole()
	{

		Id = Guid.CreateVersion7().ToString();
		ConcurrencyStamp = Guid.CreateVersion7().ToString();
	}

	public bool IsDefault { get; set; }
	public bool IsDeleted { get; set; }
}
