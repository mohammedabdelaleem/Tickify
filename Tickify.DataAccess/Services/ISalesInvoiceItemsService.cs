namespace Tickify.DataAccess.Services;

public interface ISalesInvoiceItemsService
{
	public Task<List<SalesInvoiceItem>> GetSalesInvoiceItemsForSalesInvoiceId(int id, CancellationToken cancellationToken = default);

	public Task<bool> SaveAsync(IList<SalesInvoiceItem> Items, int salesInvoiceId, bool isNew, CancellationToken cancellationToken = default);
}
