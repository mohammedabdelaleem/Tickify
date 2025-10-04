namespace Tickify.DataAccess.Services;

public interface ITicketService
{
 Task<decimal> CalculateTicketPriceAsync(int benchId, decimal basePrice, CancellationToken cancellationToken = default);
}
