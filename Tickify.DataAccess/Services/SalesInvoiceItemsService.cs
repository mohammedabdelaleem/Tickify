

namespace Tickify.DataAccess.Services;
// don't forget 
	// order : sales Invoice
	// order details : sales Invoice items

public class SalesInvoiceItemsService(AppDbContext context) : ISalesInvoiceItemsService
{
	private readonly AppDbContext _context = context;

	public async Task<List<SalesInvoiceItem>> GetSalesInvoiceItemsForSalesInvoiceId(int id, CancellationToken	cancellationToken=default)
			=>await _context.SalesInvoiceItems
				.Include(x=>x.Movie)
				.Where(x=>x.InvoiceId == id)
				.ToListAsync(cancellationToken);


	// dealing With 2 Lists
	public async Task<bool> SaveAsync(IList<SalesInvoiceItem> items, int salesInvoiceId, bool isNew, CancellationToken cancellationToken = default)
	{
		// get those which sales invoice id = comming sales invoice 
		List<SalesInvoiceItem> dbSalesInvoiceItems =
			await GetSalesInvoiceItemsForSalesInvoiceId(salesInvoiceId, cancellationToken);


		foreach (var newItem in items)
		{
			var existingItemDb = await _context.SalesInvoiceItems
						   .Where(x => x.Id == newItem.Id)
						   .FirstOrDefaultAsync(cancellationToken);

			if (existingItemDb != null)
			{
				newItem.Adapt(existingItemDb);

				// Make sure IDs are not overridden
				existingItemDb.InvoiceId = salesInvoiceId;

				//existingItemDb.Id = existingItemDb.Id; // keep primary key ====> mapster

				//_context.Update(existingItemDb);
				/*
				 
				    When you load an entity via EF Core (FirstOrDefaultAsync), it’s already being tracked.
					After Adapt, EF knows it’s modified, so you don’t need to call _context.Update(existingItemDb).
					⚠️ Calling Update can mark all properties as modified, even those that didn’t change.
                    Remove it, unless you’re working with detached entities. 

				 * */
			}
			else
			{
				newItem.InvoiceId = salesInvoiceId;
			await	_context.SalesInvoiceItems.AddAsync(newItem, cancellationToken);
			}
		}


		// Delete missing items
		foreach (var dbItem in dbSalesInvoiceItems)
		{
			if (!items.Any(x => x.Id == dbItem.Id))
			{
				_context.SalesInvoiceItems.Remove(dbItem);
			}
		}

		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}
}
