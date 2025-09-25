using System.Threading;

namespace Tickify.Entities.Repositories
{
    public interface IUnitIfWork : IDisposable
    {
        IActorRepository Actor { get; }
		IProducerRepository Producer { get; }
		public ICinemaRepository Cinema { get; set; }
		public IMovieRepository Movie { get; set; }




		Task<int> CompleteAsync(CancellationToken cancellationToken = default); // save changes
    }
}
