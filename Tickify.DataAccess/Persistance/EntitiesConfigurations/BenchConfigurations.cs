namespace Tickify.DataAccess.Persistance.EntitiesConfigurations;

public class BenchConfigurations : IEntityTypeConfiguration<Bench>
{
	public void Configure(EntityTypeBuilder<Bench> builder)
	{
	builder.HasKey(e => e.Id);

		builder.HasOne(x => x.Hall)
			.WithMany(x => x.Benches)
			.HasForeignKey(x => x.HallId);

		builder.HasData(
	new Bench { Id = 1, Number = 1, HallId = 1, PriceFactor = 1.20m },
	new Bench { Id = 2, Number = 2, HallId = 1, PriceFactor = 1.20m },
	new Bench { Id = 3, Number = 3, HallId = 1, PriceFactor = 1.10m },
	new Bench { Id = 4, Number = 4, HallId = 1, PriceFactor = 1.10m },
	new Bench { Id = 5, Number = 5, HallId = 1, PriceFactor = 1.05m },
	new Bench { Id = 6, Number = 6, HallId = 1, PriceFactor = 1.05m },
	new Bench { Id = 7, Number = 7, HallId = 1, PriceFactor = 1.05m },
	new Bench { Id = 8, Number = 8, HallId = 1, PriceFactor = 1.00m },
	new Bench { Id = 9, Number = 9, HallId = 1, PriceFactor = 1.00m },
	new Bench { Id = 10, Number = 10, HallId = 1, PriceFactor = 1.00m }

);
	}
}
