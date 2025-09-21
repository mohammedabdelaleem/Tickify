namespace Tickify.Mvc.Persistance.EntitiesConfigurations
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
					ImagePath = "/uploads/producers/images.webp",
					CountryId = 76 // United Kingdom
				},
				new Producer
				{
					Id = 2,
					FullName = "Steven Spielberg",
					Bio = "One of the most successful directors and producers in film history.",
					ImagePath = "/uploads/producers/images (1).webp",
					CountryId = 77 // United States
				},
				new Producer
				{
					Id = 3,
					FullName = "Quentin Tarantino",
					Bio = "American filmmaker known for stylized storytelling and dialogue-driven films.",
					ImagePath = "/uploads/producers/images (2).webp",
					CountryId = 77
				},
				new Producer
				{
					Id = 4,
					FullName = "Kathleen Kennedy",
					Bio = "American film producer and president of Lucasfilm, known for producing Star Wars films.",
					ImagePath = "/uploads/producers/images (3).webp",
					CountryId = 77
				},
				new Producer
				{
					Id = 5,
					FullName = "Guillermo del Toro",
					Bio = "Mexican filmmaker, author, and actor, known for fantasy and horror films.",
					ImagePath = "/uploads/producers/licensed-image.webp",
					CountryId = 142 // Mexico
				}
			);
		}
	}
}
