using System.Threading;

namespace Tickify.Entities.Repositories
{
    public interface IUnitIfWork : IDisposable
    {
        IActorRepository Actor { get; }
		IMovieRepository Movie { get; set; }
		IProducerRepository Producer { get; }
		ICinemaRepository Cinema { get; set; }
		IHallRepository Hall { get; set; }
		IBenchRepository Bench { get; set; }


		Task<int> CompleteAsync(CancellationToken cancellationToken = default); // save changes
    }
}
