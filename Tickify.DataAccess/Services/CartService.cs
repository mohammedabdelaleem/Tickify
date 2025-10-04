using Newtonsoft.Json;
using Tickify.DataAccess.Extensions;
using Tickify.Entities.ViewModels;

namespace Tickify.DataAccess.Services;

// cart is temporarly 
// when user make an order we grap the cart item from temp(cart) to DB (persistant: Order == SalesInvoice) Table
public class CartService(
	IHttpContextAccessor httpContextAccessor,
	IUnitIfWork unitIfWork,
	ISalesInvoiceService salesInvoiceService,
	ITicketService ticketService) : ICartService
{
	private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
	private readonly IUnitIfWork _unitIfWork = unitIfWork;
	private readonly ISalesInvoiceService _salesInvoiceService = salesInvoiceService;
	private readonly ITicketService _ticketService = ticketService;

	// Helper to build unique cookie key per user
	private string GetCartKey(string userId)
	{
		return $"{SharedData.StateManagementKey}_{userId}";
	}

	public ShoppingCart Get(string userId)
	{
		var key = GetCartKey(userId);
		var cart = _httpContextAccessor.HttpContext.Request.Cookies[key] ?? string.Empty;
		ShoppingCart shoppingCart;

		if (cart == string.Empty)
		{
			shoppingCart = new ShoppingCart { UserId = userId };
		}
		else
		{
			shoppingCart = JsonConvert.DeserializeObject<ShoppingCart>(cart)!;
			shoppingCart.UserId = userId; // ensure userId is set
		}
		return shoppingCart;
	}

	public async Task AddToCart(int movieId,int benchClass, string userId, CancellationToken cancellationToken = default)
	{
		try
		{
			var item = await _unitIfWork.Movie.GetAsync(x=>x.Id == movieId, cancellationToken: cancellationToken);

			ShoppingCart cart = Get(userId);
			if (cart.Items.FirstOrDefault(x => x.MovieId == movieId) is { } cartItem)
			{
				cartItem.Quantity++;

				// todo : update price dependening on Bench Class


				cartItem.Total = cartItem.Price * cartItem.Quantity;
			}
			else
			{
			var newCartItem = 	new ShoppingCartItem()
				{
					MovieId = movieId,
					MovieName = item.Name,
					IamgeName = item.ImagePath,
					BenchClass = benchClass,
					Quantity = 1,
					Price = item.Price,
					//Total = item.Price,  // Qty = 1 at first 
				};

				(newCartItem.FinalPrice,newCartItem.PriceFactor)  = await _ticketService.CalculateTicketPriceAsync(benchClass, item.Price, cancellationToken);
				newCartItem.Total = newCartItem.Price;
				
				cart.Items.Add(newCartItem);

			}

			UpdateCart(cart, userId);
		}
		catch (Exception ex)
		{
			//log 
		}
	}

	public bool UpdateQuantity(int MovieId, int quantity, string userId, CancellationToken cancellationToken = default)
	{
		// todo : update price dependening on Bench Class

		ShoppingCart cart = Get(userId);
		if (cart.Items.FirstOrDefault(x => x.MovieId == MovieId) is { } cartItem)
		{
			cartItem.Quantity = quantity;
			cartItem.Total = cartItem.Price * cartItem.Quantity;
		}

		UpdateCart(cart, userId);

		return true;
	}


	// when saving an order we need address, username , phone,..
	public async Task<int> SaveOrderAsync(ShoppingCart? cart, OrderVm model, string userId, CancellationToken cancellationToken = default)
	{
		try
		{

			// fill sales invoice items List
			// order details
			var lstInvoiceItems = new List<SalesInvoiceItem>();
			foreach (var cartItem in cart?.Items!)
			{
				lstInvoiceItems.Add(new SalesInvoiceItem
				{
					MovieId = cartItem.MovieId,
					Qty = cartItem.Quantity,
					InvoicePrice = cartItem.Price,
					BenchClass = cartItem.BenchClass,
					 PriceFactor =Math.Round( cartItem.PriceFactor  , 2),
					 FinalPrice = Math.Round(cartItem.FinalPrice, 2),
					
					Total = Math.Round(cartItem.Quantity * cartItem.FinalPrice, 2),
				});
			}

			// assign sales items into a new invoice
			var salesInvoiceObj = new SalesInvoice()
			{
				CreatedDate = DateTime.UtcNow,
				CreatedBy = _httpContextAccessor.HttpContext?.User.GetUserId()!,
				UserId = userId,
				InvoiceDate = DateTime.UtcNow,
				DelivryDate = DateTime.UtcNow.AddDays(5),       //////
				Address = model.Address,
				Phone = model.Phone,
				Notes = model.Notes,
				City = model.City,
				UserName = model.CustomerName,

				OrderStatus = SharedData.Status.Pending,
				PaymentStatus = SharedData.Status.Pending,

				Total = lstInvoiceItems.Sum(x => x.Total),

				//SalesInvoiceItems = lstInvoiceItems, // when adding sales invoice it will adding this list , but this ok when adding new invoice but what if we need to update [comparing 2 lists]
			};

			await _salesInvoiceService.SaveAsync(salesInvoiceObj, lstInvoiceItems, true, userId, cancellationToken);


			// clear cart after ckecking out the order 
			ClearCart(userId);
			return salesInvoiceObj.Id;
		}
		catch (Exception e)
		{
			return -1;
		}
	}

	public bool Delete(int MovieId, string userId)
	{
		var cart = Get(userId);

		var cartItem = cart.Items.FirstOrDefault(x => x.MovieId == MovieId);
		cart.Items.Remove(cartItem);
		UpdateCart(cart, userId);
		return true;
	}

	public bool ClearCart(string userId)
	{
		try
		{
			var key = GetCartKey(userId);

			// reset cart
			var emptyCart = new ShoppingCart
			{
				UserId = userId,
				Items = [],
				Total = 0
			};

			// overwrite cookie with empty cart
			_httpContextAccessor.HttpContext.Response.Cookies.Append(
				key,
				JsonConvert.SerializeObject(emptyCart),
				new CookieOptions
				{
					Expires = DateTimeOffset.Now.AddDays(7),
					HttpOnly = true, // optional for added security
					Secure = true // optional if you use HTTPS
				});

			return true;
		}
		catch (Exception ex)
		{
			//log 
			return false;
		}
	}

	private void UpdateCart(ShoppingCart cart, string userId)
	{
		//todo
		// when we remove item image during the app lifecycle 
		// the shopping cart still has the old one 
		// so when you need to show the item at the shopping cart unfortionatly the image name not found at the server storage 
		// when update or remove the item image , i need to update the shopping cart items default image's

		cart.Total = cart.Items.Sum(x => x.Total);
		var key = GetCartKey(userId);

		_httpContextAccessor.HttpContext.Response.Cookies.Append(
			key,
			JsonConvert.SerializeObject(cart),
			new CookieOptions
			{
				Expires = DateTimeOffset.Now.AddDays(10),
				HttpOnly = true, // optional for added security
				Secure = true // optional if you use HTTPS
			});
	}


	public int GetCartCount(string userId) => Get(userId).Items.Count();

}
