namespace Tickify.Entities.ViewModels;

public class VerifyEmailVm
{

	[Required, EmailAddress]
	public string Email { get; set; }
}
