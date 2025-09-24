namespace Tickify.Mvc.Services;

public interface ICountryService
{
	Task<IEnumerable<Country>> GetAllAsync(CancellationToken cancellationToken=default);
}
