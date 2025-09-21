

namespace Tickify.Mvc.Persistance.EntitiesConfigurations
{
	public class MovieConfigurations : IEntityTypeConfiguration<Movie>
	{
		public void Configure(EntityTypeBuilder<Movie> builder)
		{
			builder.HasData(
				new Movie
				{
					Id = 1,
					Name = "Inception",
					Description = "A skilled thief is given a chance at redemption if he can successfully perform inception.",
					StartDate = new DateTime(2025, 6, 1),
					EndDate = new DateTime(2025, 6, 30),
					Price = 12.5,
					Category = MovieCategory.ScienceFiction,
					ImagePath = "/uploads/movies/download (4).jpeg",
					CinemaId = 1,       // belongs to IMAX
					ProducerId = 1      // Christopher Nolan
				},
				new Movie
				{
					Id = 2,
					Name = "The Dark Knight",
					Description = "Batman faces the Joker, a criminal mastermind who plunges Gotham into chaos.",
					StartDate = new DateTime(2025, 7, 1),
					EndDate = new DateTime(2025, 7, 31),
					Price = 10.0,
					Category = MovieCategory.Action,
					ImagePath = "/uploads/movies/download.jpeg",
					CinemaId = 1,       // IMAX
					ProducerId = 1      // Christopher Nolan
				},
				new Movie
				{
					Id = 3,
					Name = "La La Land",
					Description = "A jazz musician and an aspiring actress fall in love while pursuing their dreams.",
					StartDate = new DateTime(2025, 8, 1),
					EndDate = new DateTime(2025, 8, 31),
					Price = 9.5,
					Category = MovieCategory.Musical,
					ImagePath = "/uploads/movies/download (1).jpeg",
					CinemaId = 2,       // City Cinema
					ProducerId = 2      // Damien Chazelle (if you want real one, or keep Feige)
				},
				new Movie
				{
					Id = 4,
					Name = "Parasite",
					Description = "A poor family schemes to become employed by a wealthy household.",
					StartDate = new DateTime(2025, 9, 1),
					EndDate = new DateTime(2025, 9, 30),
					Price = 11.0,
					Category = MovieCategory.Drama,
					ImagePath = "/uploads/movies/download (2).jpeg",
					CinemaId = 2,       // City Cinema
					ProducerId = 2
				},
				new Movie
				{
					Id = 5,
					Name = "Avengers: Endgame",
					Description = "The Avengers assemble once more to undo Thanos' actions and restore balance.",
					StartDate = new DateTime(2025, 10, 1),
					EndDate = new DateTime(2025, 10, 31),
					Price = 15.0,
					Category = MovieCategory.Action,
					ImagePath = "/uploads/movies/download (3).jpeg",
					CinemaId = 1,       // IMAX
					ProducerId = 2      // Kevin Feige
				}
			);
		}
	}
}
