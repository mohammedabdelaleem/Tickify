namespace Tickify.Mvc.Persistance.EntitiesConfigurations;

	public class ActorConfigurations : IEntityTypeConfiguration<Actor>
	{
		public void Configure(EntityTypeBuilder<Actor> builder)
		{
			builder.HasData(
				new Actor
				{
					Id = 1,
					FullName = "Leonardo DiCaprio",
					Bio = "American actor and film producer, known for roles in Titanic and Inception.",
					ImagePath = "/uploads/actors/leonardo.webp",
					CountryId = 77 // United States
				},
				new Actor
				{
					Id = 2,
					FullName = "Scarlett Johansson",
					Bio = "American actress and singer, famous for Black Widow in the Marvel Cinematic Universe.",
					ImagePath = "/uploads/actors/scarlett.webp",
					CountryId = 77
				},
				new Actor
				{
					Id = 3,
					FullName = "Tom Hanks",
					Bio = "American actor, known for Forrest Gump, Cast Away, and Saving Private Ryan.",
					ImagePath = "/uploads/actors/tom.webp",
					CountryId = 77
				},
				new Actor
				{
					Id = 4,
					FullName = "Emma Watson",
					Bio = "English actress, model, and activist, famous for her role as Hermione Granger in Harry Potter.",
					ImagePath = "/uploads/actors/emma.jpeg",
					CountryId = 76 // United Kingdom
				},
				new Actor
				{
					Id = 5,
					FullName = "Christian Bale",
					Bio = "English actor, famous for The Dark Knight trilogy and American Psycho.",
					ImagePath = "/uploads/actors/bale.jpeg",
					CountryId = 76
				}
			);
		}
	}
