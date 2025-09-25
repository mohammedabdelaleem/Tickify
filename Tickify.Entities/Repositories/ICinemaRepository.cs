namespace Tickify.Entities.Repositories
{
    public interface ICinemaRepository : IGenericRepository<Cinema>
    {
		//void Update(Actor product, CancellationToken cancellationToken=default);
	
		 Task<string> GetImageFileAsync(int itemId, CancellationToken cancellationToken);

	}
}
