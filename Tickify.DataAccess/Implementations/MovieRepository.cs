
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Tickify.DataAccess.Implementations
{
	public class MovieRepository : GenericRepository<Movie>, IMovieRepository
	{
		private readonly AppDbContext _context;

		public MovieRepository(AppDbContext context) : base(context)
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
