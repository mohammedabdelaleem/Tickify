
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

		public Task<List<Actor>> GetAllActorsAsync(int movieId, CancellationToken cancellationToken)
		{
			return _context.Actors_Movies
				.Include(a => a.Actor)
				.Where(x=>x.MovieId == movieId)
				.ProjectToType<Actor>()
				.ToListAsync(cancellationToken);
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
