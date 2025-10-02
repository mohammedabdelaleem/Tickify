namespace Tickify.DataAccess.Services;

public interface ICountryService
{
	Task<IEnumerable<Country>> GetAllAsync(CancellationToken cancellationToken=default);
}
