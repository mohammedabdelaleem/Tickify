
using Microsoft.EntityFrameworkCore;

namespace Tickify.Entities.Repositories
{
    public interface IBenchRepository : IGenericRepository<Bench>
    {
		Task<Bench?> GetFirstFreeAsync(int benchClass, CancellationToken cancellationToken = default);
	}
}
