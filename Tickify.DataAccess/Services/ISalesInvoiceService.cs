namespace Tickify.DataAccess.Services;


public interface ISalesInvoiceService
{
	Task<List<VwSalesInvoice>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<List<VwSalesInvoice>> GetAllByUserIdAsync(string userId, CancellationToken cancellationToken = default);

	Task<VwSalesInvoice?> GetFromVwAsync(int id, CancellationToken cancellationToken = default);
	Task<SalesInvoice?> GetFromTblAsync(int id, CancellationToken cancellationToken = default);

	Task<bool> SaveAsync(SalesInvoice Item, List<SalesInvoiceItem> lstItems, bool isNew, string userId, CancellationToken cancellationToken = default);
	Task<bool> CompleteAsync(SalesInvoice invoice, CancellationToken cancellationToken = default);
	Task<bool> UpdateSalesInvoiceStatusAsync(int InvoiceId, string status, string paymentStatus, CancellationToken cancellationToken = default);
	Task<bool> UpdateSalesInvoiceSessionAsync(int InvoiceId, string? sessionsId = default, string? paymentIntentId = default, CancellationToken cancellationToken = default);
	Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
	decimal CalculateTotalAmount(List<SalesInvoiceItem> lstItems);


}
