
namespace Tickify.DataAccess.Implementations
{
    public class ActorRepository : GenericRepository<Actor>, IActorRepository
    {
        private readonly AppDbContext context;

        public ActorRepository(AppDbContext context) : base(context)
        {
            this.context = context;
        }

        public void Update(Actor actor)
        {
          

        }
    }
}
