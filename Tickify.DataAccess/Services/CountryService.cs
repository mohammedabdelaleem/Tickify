namespace Tickify.DataAccess.Services;

public class CountryService(AppDbContext context) : ICountryService
{
	private readonly AppDbContext _context = context;

	public async Task<IEnumerable<Country>> GetAllAsync(CancellationToken cancellationToken= default)=> await _context.Countries.ToListAsync(cancellationToken);
	
}
