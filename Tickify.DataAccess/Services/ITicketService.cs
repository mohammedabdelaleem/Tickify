namespace Tickify.DataAccess.Services;

public interface ITicketService
{
 Task<(decimal,decimal)> CalculateTicketPriceAsync(int benchId, decimal basePrice, CancellationToken cancellationToken = default);
}
