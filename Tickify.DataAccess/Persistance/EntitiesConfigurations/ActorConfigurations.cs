namespace Tickify.DataAccess.Persistance.EntitiesConfigurations;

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
				ImagePath = "leonardo.webp",
				CountryId = 77,
				CreatedBy = "admin",
				UpdateddBy = null,
				CreatedDate =  new DateTime(2025, 9, 23)
			},
			new Actor
			{
				Id = 2,
				FullName = "Scarlett Johansson",
				Bio = "American actress and singer, famous for Black Widow in the Marvel Cinematic Universe.",
				ImagePath = "scarlett.webp",
				CountryId = 77,
				CreatedBy = "admin",
				UpdateddBy = null,
				CreatedDate =  new DateTime(2025, 9, 23)
			},
			new Actor
			{
				Id = 3,
				FullName = "Tom Hanks",
				Bio = "American actor, known for Forrest Gump, Cast Away, and Saving Private Ryan.",
				ImagePath = "tom.webp",
				CountryId = 77,
				CreatedBy = "admin",
				UpdateddBy = null,
				CreatedDate =  new DateTime(2025, 9, 23)
			},
			new Actor
			{
				Id = 4,
				FullName = "Emma Watson",
				Bio = "English actress, model, and activist, famous for her role as Hermione Granger in Harry Potter.",
				ImagePath = "emma.jpeg",
				CountryId = 76,
				CreatedBy = "admin",
				UpdateddBy = null,
				CreatedDate =  new DateTime(2025, 9, 23)
			},
			new Actor
			{
				Id = 5,
				FullName = "Christian Bale",
				Bio = "English actor, famous for The Dark Knight trilogy and American Psycho.",
				ImagePath = "bale.jpeg",
				CountryId = 76,
				CreatedBy = "admin",
				UpdateddBy = null,
				CreatedDate =  new DateTime(2025, 9, 23)
			}
		);
	}
}
