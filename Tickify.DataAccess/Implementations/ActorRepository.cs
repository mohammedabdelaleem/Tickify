
using Mapster;

namespace Tickify.DataAccess.Implementations
{
	public class ActorRepository : GenericRepository<Actor>, IActorRepository
	{
		private readonly AppDbContext context;

		public ActorRepository(AppDbContext context) : base(context)
		{
			this.context = context;
		}

		public void Update(Actor actor, CancellationToken cancellationToken = default)
		{
			var actorDb = Get(x => x.Id == actor.Id, cancellationToken: cancellationToken);
			actor.Adapt(actorDb);
		}


	}
}
