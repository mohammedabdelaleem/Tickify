
namespace Tickify.DataAccess.Persistance.EntitiesConfigurations;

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


		builder.HasData(
			   // Inception (MovieId = 1)
			   new Actor_Movie { Id = 1, ActorId = 1, MovieId = 1 }, // Leonardo DiCaprio
			   new Actor_Movie { Id = 2, ActorId = 3, MovieId = 1 }, // Emma Stone (just as example)
			   new Actor_Movie { Id = 3, ActorId = 5, MovieId = 1 }, // Robert Downey Jr.
			   new Actor_Movie { Id = 4, ActorId = 2, MovieId = 1 }, // Christian Bale

			   // The Dark Knight (MovieId = 2)
			   new Actor_Movie { Id = 5, ActorId = 2, MovieId = 2 }, // Christian Bale
			   new Actor_Movie { Id = 6, ActorId = 1, MovieId = 2 }, // DiCaprio
			   new Actor_Movie { Id = 7, ActorId = 3, MovieId = 2 }, // Emma Stone
			   new Actor_Movie { Id = 8, ActorId = 5, MovieId = 2 }, // RDJ

			   // La La Land (MovieId = 3)
			   new Actor_Movie { Id = 9, ActorId = 3, MovieId = 3 }, // Emma Stone
			   new Actor_Movie { Id = 10, ActorId = 1, MovieId = 3 }, // DiCaprio
			   new Actor_Movie { Id = 11, ActorId = 2, MovieId = 3 }, // Bale
			   new Actor_Movie { Id = 12, ActorId = 5, MovieId = 3 }, // RDJ

			   // Parasite (MovieId = 4)
			   new Actor_Movie { Id = 13, ActorId = 4, MovieId = 4 }, // Song Kang-ho
			   new Actor_Movie { Id = 14, ActorId = 3, MovieId = 4 }, // Emma Stone
			   new Actor_Movie { Id = 15, ActorId = 1, MovieId = 4 }, // DiCaprio
			   new Actor_Movie { Id = 16, ActorId = 2, MovieId = 4 }, // Bale

			   // Avengers: Endgame (MovieId = 5)
			   new Actor_Movie { Id = 17, ActorId = 5, MovieId = 5 }, // RDJ
			   new Actor_Movie { Id = 18, ActorId = 1, MovieId = 5 }, // DiCaprio (as filler)
			   new Actor_Movie { Id = 19, ActorId = 3, MovieId = 5 }, // Emma Stone
			   new Actor_Movie { Id = 20, ActorId = 4, MovieId = 5 }  // Song Kang-ho
		   );
	}
}
