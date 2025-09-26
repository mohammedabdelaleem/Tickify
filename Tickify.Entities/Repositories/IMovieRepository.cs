
using Microsoft.EntityFrameworkCore;

namespace Tickify.Entities.Repositories
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
		//void Update(Actor product, CancellationToken cancellationToken=default);
	
		 Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken);
		Task<List<Actor>> GetAllActorsAsync(int movieId,CancellationToken cancellationToken);
	}
}
