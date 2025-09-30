

namespace Tickify.DataAccess.Persistance.EntitiesConfigurations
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
					Price = 12.5m,
					Category = MovieCategory.ScienceFiction,
					ImagePath = "download (4).jpeg",
					CinemaId = 1,
					ProducerId = 1,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Movie
				{
					Id = 2,
					Name = "The Dark Knight",
					Description = "Batman faces the Joker, a criminal mastermind who plunges Gotham into chaos.",
					StartDate = new DateTime(2025, 7, 1),
					EndDate = new DateTime(2025, 7, 31),
					Price = 10.0m,
					Category = MovieCategory.Action,
					ImagePath = "download.jpeg",
					CinemaId = 1,
					ProducerId = 1,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Movie
				{
					Id = 3,
					Name = "La La Land",
					Description = "A jazz musician and an aspiring actress fall in love while pursuing their dreams.",
					StartDate = new DateTime(2025, 8, 1),
					EndDate = new DateTime(2025, 8, 31),
					Price = 9.5m,
					Category = MovieCategory.Musical,
					ImagePath = "download (1).jpeg",
					CinemaId = 2,
					ProducerId = 2,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Movie
				{
					Id = 4,
					Name = "Parasite",
					Description = "A poor family schemes to become employed by a wealthy household.",
					StartDate = new DateTime(2025, 9, 1),
					EndDate = new DateTime(2025, 9, 30),
					Price = 11.0m,
					Category = MovieCategory.Drama,
					ImagePath = "download (2).jpeg",
					CinemaId = 2,
					ProducerId = 2,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Movie
				{
					Id = 5,
					Name = "Avengers: Endgame",
					Description = "The Avengers assemble once more to undo Thanos' actions and restore balance.",
					StartDate = new DateTime(2025, 10, 1),
					EndDate = new DateTime(2025, 10, 31),
					Price = 15.0m,
					Category = MovieCategory.Action,
					ImagePath = "download (3).jpeg",
					CinemaId = 1,
					ProducerId = 2,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				}
			);
		}

	}
}
