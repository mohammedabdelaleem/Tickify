namespace Tickify.DataAccess.Services;

public interface IActorsMoviesService
{
	public Task<List<Actor_Movie>> GetAllActorsMoviesAsync(int? movieId = null, int? actorId = null,CancellationToken cancellationToken = default); Task<List<Actor_Movie>> GetAllInShortActorsMoviesAsync(int movieId , int actorId, CancellationToken cancellationToken=default);

	Task<bool> SaveAsync(List<Actor_Movie> items , int movieId, CancellationToken cancellationToken = default);

Task<bool>RemoveAllActorsForMovieId(int movieId,  CancellationToken cancellationToken=default);
	Task<bool> RemoveRange(List<Actor_Movie> lst, CancellationToken cancellationToken = default);

}
