
namespace Tickify.Entities.Models;

public sealed class ApplicationUser : IdentityUser
{
	public ApplicationUser()
	{
		Id = Guid.CreateVersion7().ToString();
		ConcurrencyStamp = Guid.CreateVersion7().ToString();
	}
	public string FullName { get; set; } = string.Empty;
	public bool IsDisabled { get; set; }
}
