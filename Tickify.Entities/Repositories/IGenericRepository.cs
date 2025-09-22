using System.Linq.Expressions;

namespace Tickify.Entities.Repositories
{
    public interface IGenericRepository<T> where T : class
    {

        // context.Categories.ToList();
        // context.Categories.Include("Products").ToList();
        // context.Categories.Where(c=>c.Id==id).ToList();
        Task< IEnumerable<T>> GetAll(Expression<Func<T,bool>>? predicate =null, string? include=null, int?size=null, CancellationToken cancellationToken = default);


		// context.Categories.ToSingleOrDefault();
		// context.Categories.Include("Products").ToSingleOrDefault();
		// context.Categories.Where(c=>c.Id==id).ToSingleOrDefault();
		Task<T?> Get(Expression<Func<T, bool>>? predicate = null, string? include = null, CancellationToken cancellationToken = default);

        void Add(T entity, CancellationToken cancellationToken = default);

        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);

    }
}
