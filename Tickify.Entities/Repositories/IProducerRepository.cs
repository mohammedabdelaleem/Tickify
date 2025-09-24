
namespace Tickify.Entities.Repositories
{
    public interface IProducerRepository : IGenericRepository<Producer>
    {
		Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken);

	}
}
