
using System.Threading.Tasks;

namespace Tickify.DataAccess.Implementations
{
	public class UnitOfWork : IUnitIfWork
    {
        private readonly AppDbContext context;

        public IActorRepository Actor{ get; set; }
		public IProducerRepository Producer { get; set; }


		public UnitOfWork(AppDbContext context)
        {
            this.context = context;
			Actor = new ActorRepository(context);
            Producer = new ProducerRepository(context);
		}
		public async Task<int> CompleteAsync(CancellationToken cancellationToken=default)
        {
           return await context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
             context.Dispose();
        }

		
	}
}
