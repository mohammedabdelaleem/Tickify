namespace Tickify.DataAccess.Implementations
{
	public class HallRepository : GenericRepository<Hall>, IHallRepository
	{
		private readonly AppDbContext _context;

		public HallRepository(AppDbContext context) : base(context)
		{
			this._context = context;
		}


		// custome for this service 
	
	
	}
}
