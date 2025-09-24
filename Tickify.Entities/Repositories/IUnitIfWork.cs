using System.Threading;

namespace Tickify.Entities.Repositories
{
    public interface IUnitIfWork : IDisposable
    {
        IActorRepository Actor { get; }
		IProducerRepository Producer { get; }

		Task<int> CompleteAsync(CancellationToken cancellationToken = default); // save changes
    }
}
