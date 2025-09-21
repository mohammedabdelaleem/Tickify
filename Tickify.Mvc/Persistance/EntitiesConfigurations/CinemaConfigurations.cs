namespace Tickify.Mvc.Persistance.EntitiesConfigurations
{
	public class CinemaConfigurations : IEntityTypeConfiguration<Cinema>
	{
		public void Configure(EntityTypeBuilder<Cinema> builder)
		{
			builder.HasData(
				new Cinema
				{
					Id = 1,
					Name = "Cineplex Downtown",
					Logo = "/uploads/cinemas/download.jpeg",
					Description = "A modern cinema located in the heart of the city with IMAX and 4DX halls.",
					Location = "Downtown, New York"
				},
				new Cinema
				{
					Id = 2,
					Name = "Grand Movie House",
					Logo = "/uploads/cinemas/download (1).jpeg",
					Description = "One of the largest cinemas in the country, offering luxury seating and Dolby Atmos sound.",
					Location = "Central Square, Los Angeles"
				},
				new Cinema
				{
					Id = 3,
					Name = "Sunset Cinemas",
					Logo = "/uploads/cinemas/download (2).jpeg",
					Description = "An open-air cinema offering a unique experience under the stars.",
					Location = "Beachfront, Miami"
				},
				new Cinema
				{
					Id = 4,
					Name = "Galaxy Multiplex",
					Logo = "/uploads/cinemas/mall.jpg",
					Description = "A multiplex with 10 screens showing the latest blockbusters.",
					Location = "Mall Avenue, Chicago"
				},
				new Cinema
				{
					Id = 5,
					Name = "Retro Classic Theatre",
					Logo = "/uploads/cinemas/download (3).jpeg",
					Description = "A vintage-style cinema focusing on classic films and indie productions.",
					Location = "Old Town, Boston"
				}
			);
		}
	}
}
