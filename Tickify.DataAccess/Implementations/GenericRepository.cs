using Mapster;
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

	public async Task SaveAsync(T entity, string userId = "xxx",CancellationToken cancellationToken = default)
	{
		if (entity.Id == 0)
		{
			entity.CreatedDate= DateTime.UtcNow;
			entity.CreatedBy = userId;
			await dbSet.AddAsync(entity, cancellationToken);
		}
		else
		{
			var entityDb = await dbSet.FirstOrDefaultAsync(x => x.Id == entity.Id, cancellationToken);

			if (entityDb == null)
				throw new InvalidOperationException($"Entity with Id {entity.Id} not found.");

			entity.Adapt(entityDb);

			entity.UpdatedDate = DateTime.UtcNow;
			entity.UpdateddBy = userId;

			//dbSet.Update(entityDb);
		}
	}


	public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, string? include = null, int? size=null ,CancellationToken cancellationToken=default)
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

	public async Task<T?> GetAsync(Expression<Func<T, bool>>? predicate = null, string? include = null, CancellationToken cancellationToken = default)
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
