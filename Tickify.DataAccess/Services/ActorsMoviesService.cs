
namespace Tickify.DataAccess.Services;

public class ActorsMoviesService(AppDbContext context) : IActorsMoviesService
{
	private readonly AppDbContext _context = context;

	public Task<List<Actor_Movie>> GetAllInShortActorsMoviesAsync(int movieId, int actorId, CancellationToken cancellationToken = default)
	{

		return _context.Actors_Movies
			.Where(x=>x.ActorId== actorId && x.MovieId == movieId)
			.ToListAsync(cancellationToken );


	}

	public Task<List<Actor_Movie>> GetAllActorsMoviesAsync(
		int? movieId=null,
		int? actorId = null,
		CancellationToken cancellationToken = default)
	{
		var query = _context.Actors_Movies
			.Include(x => x.Actor)
			.Include(x => x.Movie)
			.AsQueryable();

		if (actorId.HasValue)
			query = query.Where(x => x.ActorId == actorId.Value);

		if (movieId.HasValue)
			query = query.Where(x => x.MovieId == movieId.Value);

		return query.ToListAsync(cancellationToken);
	}

	public async Task<bool> SaveAsync(List<Actor_Movie> items, int movieId, CancellationToken cancellationToken = default)
	{
		// Get all existing actors for this movie
		var dbActorsMovie = await _context.Actors_Movies
			.Where(x => x.MovieId == movieId)
			.ToListAsync(cancellationToken);

		// Build hashsets for quick lookups
		var newActorIds = items.Select(x => x.ActorId).ToHashSet();
		var existingActorIds = dbActorsMovie.Select(x => x.ActorId).ToHashSet();

		// Add new items (those in new list but not in DB)
		var actorsToAdd = newActorIds.Except(existingActorIds);
		foreach (var actorId in actorsToAdd)
		{
			await _context.Actors_Movies.AddAsync(new Actor_Movie
			{
				ActorId = actorId,
				MovieId = movieId
			}, cancellationToken);
		}

		// Remove old items (those in DB but not in new list)
		var actorsToRemove = dbActorsMovie.Where(x => !newActorIds.Contains(x.ActorId));
		_context.Actors_Movies.RemoveRange(actorsToRemove);

		await _context.SaveChangesAsync(cancellationToken);
		return true;
		
		// at current case also we can get all movie actors => remove all of them => add the new selected items
		 
	}

	public async Task<bool> RemoveAllActorsForMovieId(int movieId, CancellationToken cancellationToken = default)
	{
		var actorsMovie = await _context.Actors_Movies.Where(x => x.MovieId == movieId).ToListAsync(cancellationToken);
	 _context.RemoveRange(actorsMovie);
		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}

	public async Task<bool> RemoveRange(List<Actor_Movie> lst, CancellationToken cancellationToken = default)
	{
		_context.Actors_Movies.RemoveRange(lst);
		await _context.SaveChangesAsync(cancellationToken);
		return true;
	}
}
