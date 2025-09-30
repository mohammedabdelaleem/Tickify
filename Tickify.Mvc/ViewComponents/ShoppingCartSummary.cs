using System.Security.Claims;

namespace Tickify.Mvc.ViewComponents;
public class ShoppingCartSummary(ICartService cartService) : ViewComponent
{
	private readonly ICartService _cartService = cartService;

	public IViewComponentResult Invoke()
	{
		var claimsIdentity = (ClaimsIdentity)User.Identity;
		var claim = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier);

		int cartCount = 0;
		if (claim != null)
		{
			cartCount = _cartService.GetCartCount(claim.Value);
		}

		return View(cartCount);
	}
}
