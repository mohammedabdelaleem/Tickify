namespace Tickify.DataAccess.Implementations
{
	public class BenchRepository : GenericRepository<Bench>, IBenchRepository
	{
		private readonly AppDbContext _context;

		public BenchRepository(AppDbContext context) : base(context)
		{
			this._context = context;
		}

		public async Task<Bench?> GetFirstFreeAsync(int benchClass, CancellationToken cancellationToken=default)=>
			await _context.Benchs
			.Where(x => x.BenchClass == benchClass && !(x.BookChairs >= x.TotalChairs))
			.OrderBy(x => x.Id) 
			.FirstOrDefaultAsync( cancellationToken);	
		}
}
