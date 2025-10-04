namespace Tickify.DataAccess.Implementations
{
	public class BenchRepository : GenericRepository<Bench>, IBenchRepository
	{
		private readonly AppDbContext _context;

		public BenchRepository(AppDbContext context) : base(context)
		{
			this._context = context;
		}

		public async Task<Bench> GetFirstFreeAsync(int benchClass, CancellationToken cancellationToken=default)=>
			await _context.Benchs.SingleAsync(x => x.BenchClass == benchClass && !x.IsFull, cancellationToken);	
		
		// custome for this service 
	
		}
}
