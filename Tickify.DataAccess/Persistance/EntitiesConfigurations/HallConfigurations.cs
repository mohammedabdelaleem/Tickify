namespace Tickify.DataAccess.Persistance.EntitiesConfigurations;

public class HallConfigurations : IEntityTypeConfiguration<Hall>
{
	public void Configure(EntityTypeBuilder<Hall> builder)
	{
		builder.HasKey(e => e.Id);

		builder.HasOne(x => x.Cinema)
			.WithMany(x => x.Halls)
			.HasForeignKey(x => x.CinemaId);

		builder.HasData(
	        new Hall { Id = 1, Name = "Hall A", CinemaId = 1 },
			new Hall { Id = 2, Name = "Hall B", CinemaId = 1 },
			new Hall { Id = 3, Name = "Hall A", CinemaId = 2 },
			new Hall { Id = 4, Name = "Hall B", CinemaId = 2 },
			new Hall { Id = 5, Name = "Hall C", CinemaId = 2 }


);

	}
}
