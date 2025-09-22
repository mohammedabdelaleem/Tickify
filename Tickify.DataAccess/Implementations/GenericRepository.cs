using System.Linq.Expressions;

namespace Tickify.DataAccess.Implementations;

	public class GenericRepository<T> : IGenericRepository<T> where T : class
{
	private readonly AppDbContext context;
	private DbSet<T> dbSet;
	public GenericRepository(AppDbContext context)
	{
		this.context = context;
		dbSet = context.Set<T>();
	}

	public void Add(T entity, CancellationToken cancellationToken = default)
	{
		dbSet.AddAsync(entity, cancellationToken);
	}

	public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>>? predicate = null, string? include = null, int? size=null ,CancellationToken cancellationToken=default)
	{
		IQueryable<T> query = dbSet.AsQueryable();

		if (predicate != null)
		{
			query = query.Where(predicate);
		}

		if (include != null && !string.IsNullOrWhiteSpace(include))
		{
			// context.Categories.Include("Users,Logos,Products").Tolist();
			foreach (var entity in include.Split(","))
			{
				query = query.Include(entity);
			}
		}


		return await( size== null ? query.ToListAsync(cancellationToken) : query.Take(size.Value).ToListAsync(cancellationToken));
	}

	public async Task<T?> Get(Expression<Func<T, bool>>? predicate = null, string? include = null, CancellationToken cancellationToken = default)
	{
		IQueryable<T> query = dbSet.AsQueryable();

		if (predicate != null)
		{
			query = query.Where(predicate);
		}

		if (include != null && !string.IsNullOrWhiteSpace(include))
		{
			foreach (var entity in include.Split(","))
			{
				query = query.Include(entity);
			}
		}

		return await query.SingleOrDefaultAsync(cancellationToken);
	}

	public void Remove(T entity)
	{
		dbSet.Remove(entity);
	}

	public void RemoveRange(IEnumerable<T> entities)
	{
		dbSet.RemoveRange(entities);
	}
}
