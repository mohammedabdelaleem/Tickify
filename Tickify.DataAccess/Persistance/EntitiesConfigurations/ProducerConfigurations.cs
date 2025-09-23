namespace Tickify.DataAccess.Persistance.EntitiesConfigurations
{
	public class ProducerConfigurations : IEntityTypeConfiguration<Producer>
	{
		public void Configure(EntityTypeBuilder<Producer> builder)
		{
			builder.HasData(
				new Producer
				{
					Id = 1,
					FullName = "Christopher Nolan",
					Bio = "British-American filmmaker known for his cerebral, often nonlinear storytelling.",
					ImagePath = "images.webp",
					CountryId = 76,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Producer
				{
					Id = 2,
					FullName = "Steven Spielberg",
					Bio = "One of the most successful directors and producers in film history.",
					ImagePath = "images (1).webp",
					CountryId = 77,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Producer
				{
					Id = 3,
					FullName = "Quentin Tarantino",
					Bio = "American filmmaker known for stylized storytelling and dialogue-driven films.",
					ImagePath = "images (2).webp",
					CountryId = 77,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Producer
				{
					Id = 4,
					FullName = "Kathleen Kennedy",
					Bio = "American film producer and president of Lucasfilm, known for producing Star Wars films.",
					ImagePath = "images (3).webp",
					CountryId = 77,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				},
				new Producer
				{
					Id = 5,
					FullName = "Guillermo del Toro",
					Bio = "Mexican filmmaker, author, and actor, known for fantasy and horror films.",
					ImagePath = "licensed-image.webp",
					CountryId = 142,
					CreatedBy = "admin",
					UpdateddBy = null,
					CreatedDate =  new DateTime(2025, 9, 23)
				}
			);
		}

	}
}
