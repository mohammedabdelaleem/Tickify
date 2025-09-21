
namespace Tickify.Mvc.Persistance.EntitiesConfigurations;

public class ActorMovieConfigurations : IEntityTypeConfiguration<Actor_Movie>
{
	public void Configure(EntityTypeBuilder<Actor_Movie> builder)
	{
		builder.HasOne(a => a.Movie)
			.WithMany(x => x.Actors_Movies)
			.HasForeignKey(x => x.MovieId);

		builder.HasOne(x => x.Actor)
			.WithMany(x => x.Actors_Movies)
			.HasForeignKey(x => x.ActorId);
	}
}
