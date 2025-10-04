using Tickify.Entities.ViewModels;

namespace Tickify.DataAccess.Services;

public interface ICartService
{
	ShoppingCart Get(string userId);
	Task AddToCart(int itemId, int benchClass, string userId, CancellationToken cancellationToken = default);
	Task<int> SaveOrderAsync(ShoppingCart? cart, OrderVm model,string userId, CancellationToken cancellationToken = default);
	bool UpdateQuantity(int itemId, int quantity, string userId, CancellationToken cancellationToken = default);
	bool Delete(int itemId, string userId);
	bool ClearCart(string userId);
	int GetCartCount(string userId);
}
