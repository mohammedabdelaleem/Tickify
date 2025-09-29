using System.Threading;

namespace Tickify.Entities.Repositories
{
    public interface IUnitIfWork : IDisposable
    {
        IActorRepository Actor { get; }
		IProducerRepository Producer { get; }
		 ICinemaRepository Cinema { get; set; }
		 IMovieRepository Movie { get; set; }




		Task<int> CompleteAsync(CancellationToken cancellationToken = default); // save changes
    }
}
