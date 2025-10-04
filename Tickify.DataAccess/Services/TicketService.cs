
namespace Tickify.DataAccess.Services;

public class TicketService(IUnitIfWork unitIfWork) : ITicketService
{
	private readonly IUnitIfWork _unitIfWork = unitIfWork;

	public async Task<decimal> CalculateTicketPriceAsync(int benchId, decimal basePrice, CancellationToken cancellationToken=default)
	{
		var bench = await _unitIfWork.Bench.GetAsync(x => x.Id == benchId, cancellationToken: cancellationToken);
			
		if(bench == null)
			throw new Exception("Bench not found");

		return basePrice + (basePrice * bench.PriceFactor);

	}
}
