
namespace Tickify.DataAccess.Implementations
{
    public class UnitOfWork : IUnitIfWork
    {
        private readonly AppDbContext context;

public IActorRepository Actor{ get; set; }

        public UnitOfWork(AppDbContext context)
        {
            this.context = context;
			Actor = new ActorRepository(context);
        }
        public int Complete()
        {
           return context.SaveChanges();
        }

        public void Dispose()
        {
             context.Dispose();
        }
    }
}
