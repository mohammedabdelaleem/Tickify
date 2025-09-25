namespace Tickify.DataAccess.Persistance.EntitiesConfigurations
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
					ImagePath = "download.jpeg",
					Description = "A modern cinema located in the heart of the city with IMAX and 4DX halls.",
					Location = "Downtown, New York",
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Cinema
				{
					Id = 2,
					Name = "Grand Movie House",
					ImagePath = "download (1).jpeg",
					Description = "One of the largest cinemas in the country, offering luxury seating and Dolby Atmos sound.",
					Location = "Central Square, Los Angeles",
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Cinema
				{
					Id = 3,
					Name = "Sunset Cinemas",
					ImagePath = "download (2).jpeg",
					Description = "An open-air cinema offering a unique experience under the stars.",
					Location = "Beachfront, Miami",
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Cinema
				{
					Id = 4,
					Name = "Galaxy Multiplex",
					ImagePath = "mall.jpg",
					Description = "A multiplex with 10 screens showing the latest blockbusters.",
					Location = "Mall Avenue, Chicago",
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Cinema
				{
					Id = 5,
					Name = "Retro Classic Theatre",
					ImagePath = "download (3).jpeg",
					Description = "A vintage-style cinema focusing on classic films and indie productions.",
					Location = "Old Town, Boston",
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				}
			);
		}

	}
}
