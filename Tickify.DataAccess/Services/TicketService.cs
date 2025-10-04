
namespace Tickify.DataAccess.Services;

public class TicketService(IUnitIfWork unitIfWork) : ITicketService
{
	private readonly IUnitIfWork _unitIfWork = unitIfWork;

	public async Task<(decimal, decimal)> CalculateTicketPriceAsync(int benchClass, decimal basePrice, CancellationToken cancellationToken=default)
	{

		var bench = await _unitIfWork.Bench.GetFirstFreeAsync(benchClass, cancellationToken: cancellationToken);
			
		if(bench == null)
			throw new Exception("Bench not found");

		return (basePrice + (basePrice * bench.PriceFactor), bench.ExtraPercentage);
	}
}
