using Mapster;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Tickify.DataAccess.Implementations;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
	private readonly AppDbContext context;
	private DbSet<T> dbSet;
	public GenericRepository(AppDbContext context)
	{
		this.context = context;
		dbSet = context.Set<T>();
	}



	public async Task<IEnumerable<T>> GetAllAsync(
		Expression<Func<T, bool>>? predicate = null,
		//string? include = null,
		Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
		int? size = null,
		int? skip = null,
		CancellationToken cancellationToken = default)
	{
		IQueryable<T> query = dbSet.AsQueryable();

		// Filtering
		if (predicate != null)
		{
			query = query.Where(predicate);
		}

		// Includes (string-based)
		//if (!string.IsNullOrWhiteSpace(include))
		//{
		//	foreach (var entity in include.Split(",", StringSplitOptions.RemoveEmptyEntries))
		//	{
		//		query = query.Include(entity.Trim());
		//	}
		//}

		if (include != null)
		{
			query = include(query);
		}

		// Paging (skip + take)
		if (skip.HasValue)
		{
			query = query.Skip(skip.Value);
		}

		if (size.HasValue)
		{
			query = query.Take(size.Value);
		}

		return await query.ToListAsync(cancellationToken);
	}

	public async Task<IEnumerable<SimpleEntity>> GetAllInShortAsync(
	Expression<Func<T, bool>>? predicate = null,
	//string? include = null,
	Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
	int? size = null,
	int? skip = null,
	CancellationToken cancellationToken = default)
	{
		IQueryable<T> query = dbSet.AsQueryable();

		// Filtering
		if (predicate != null)
		{
			query = query.Where(predicate);
		}

		

		if (include != null)
		{
			query = include(query);
		}

		// Paging (skip + take)
		if (skip.HasValue)
		{
			query = query.Skip(skip.Value);
		}

		if (size.HasValue)
		{
			query = query.Take(size.Value);
		}

		return await query.
			ProjectToType<SimpleEntity>()
			.ToListAsync(cancellationToken);
	}


	public async Task<T?> GetAsync(Expression<Func<T, bool>>? predicate = null,
//string? include = null,
Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
		CancellationToken cancellationToken = default)
	{
		IQueryable<T> query = dbSet.AsQueryable();

		if (predicate != null)
		{
			query = query.Where(predicate);
		}

		//if (include != null && !string.IsNullOrWhiteSpace(include))
		//{
		//	foreach (var entity in include.Split(","))
		//	{
		//		query = query.Include(entity);
		//	}
		//}

		if (include != null)
		{
			query = include(query);
		}

		return await query.SingleOrDefaultAsync(cancellationToken);
	}

	public async Task SaveAsync(T entity, string userId = "xxx", CancellationToken cancellationToken = default)
	{
		if (entity.Id == 0)
		{
			entity.CreatedDate = DateTime.UtcNow;
			entity.CreatedBy = userId;
			await dbSet.AddAsync(entity, cancellationToken);
		}
		else
		{
			var entityDb = await dbSet.FirstOrDefaultAsync(x => x.Id == entity.Id, cancellationToken);

			if (entityDb == null)
				throw new InvalidOperationException($"Entity with Id {entity.Id} not found.");

			// todo: handle 2 lists if the entity is movie

			entity.Adapt(entityDb);

			entity.UpdatedDate = DateTime.UtcNow;
			entity.UpdateddBy = userId;

			//dbSet.Update(entityDb);
		}
	}


	public bool Remove(T entity)
	{

		dbSet.Remove(entity);
		return true;
	}

	public bool RemoveRange(IEnumerable<T> entities)
	{
		dbSet.RemoveRange(entities);
		return true;
	}


}
