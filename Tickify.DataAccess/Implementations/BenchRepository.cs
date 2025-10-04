namespace Tickify.DataAccess.Implementations
{
	public class BenchRepository : GenericRepository<Bench>, IBenchRepository
	{
		private readonly AppDbContext _context;

		public BenchRepository(AppDbContext context) : base(context)
		{
			this._context = context;
		}


		// custome for this service 
	
		}
}
