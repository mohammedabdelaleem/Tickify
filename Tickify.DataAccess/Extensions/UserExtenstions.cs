using System.Security.Claims;

namespace Tickify.DataAccess.Extensions;

public static class UserExtenstions
{
	public static string? GetUserId(this ClaimsPrincipal user) =>
		user.FindFirstValue(ClaimTypes.NameIdentifier);
}
