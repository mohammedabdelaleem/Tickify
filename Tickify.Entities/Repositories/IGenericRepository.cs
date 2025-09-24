using System.Linq.Expressions;

namespace Tickify.Entities.Repositories
{
    public interface IGenericRepository<T> where T : class
    {

        // context.Categories.ToList();
        // context.Categories.Include("Products").ToList();
        // context.Categories.Where(c=>c.Id==id).ToList();
        Task< IEnumerable<T>> GetAllAsync(Expression<Func<T,bool>>? predicate =null, string? include=null, int?size=null, CancellationToken cancellationToken = default);


		// context.Categories.ToSingleOrDefault();
		// context.Categories.Include("Products").ToSingleOrDefault();
		// context.Categories.Where(c=>c.Id==id).ToSingleOrDefault();
		Task<T?> GetAsync(Expression<Func<T, bool>>? predicate = null, string? include = null, CancellationToken cancellationToken = default);

		Task SaveAsync(T entity,string userId="xxx", CancellationToken cancellationToken = default);

        bool Remove(T entity);
        bool RemoveRange(IEnumerable<T> entities);

    }
}
