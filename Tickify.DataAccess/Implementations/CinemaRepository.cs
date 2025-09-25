namespace Tickify.DataAccess.Implementations
{
	public class CinemaRepository : GenericRepository<Cinema>, ICinemaRepository
	{
		private readonly AppDbContext _context;

		public CinemaRepository(AppDbContext context) : base(context)
		{
			this._context = context;
		}


		// custome for this service 
	
		public async Task<string> GetImageFileAsync(int id, CancellationToken cancellationToken)
		{
			var item = await GetAsync(x=>x.Id == id, cancellationToken: cancellationToken);

			return (item != null && !string.IsNullOrEmpty(item.ImagePath)) ?
						 item.ImagePath : "x.png";

		}
	}
}
