
using Microsoft.EntityFrameworkCore;

namespace Tickify.Entities.Repositories
{
    public interface IActorRepository :IGenericRepository<Actor>
    {
		//void Update(Actor product, CancellationToken cancellationToken=default);
	
		 Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken);

	}
}
