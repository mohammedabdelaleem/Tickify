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
	new Bench
	{
		Id = 1,
		BenchClass = 1,
		HallId = 1,
		NumberOfChairs = 20,
		PriceFactor = 1.20m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	},
	new Bench
	{
		Id = 2,
		BenchClass = 1,
		NumberOfChairs = 20,
		HallId = 1,
		PriceFactor = 1.20m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	},
	new Bench
	{
		Id = 3,
		BenchClass = 1,
		NumberOfChairs = 20,
		HallId = 1,
		PriceFactor = 1.10m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	},
	new Bench
	{
		Id = 4,
		BenchClass = 2,
		NumberOfChairs = 20,
		HallId = 1,
		PriceFactor = 1.10m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	},
	new Bench
	{
		Id = 5,
		BenchClass = 2,
		NumberOfChairs = 20,
		HallId = 1,
		PriceFactor = 1.05m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	},
	new Bench
	{
		Id = 6,
		BenchClass = 2,
		NumberOfChairs = 20,
		HallId = 1,
		PriceFactor = 1.05m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	},
	new Bench
	{
		Id = 7,
		BenchClass = 3,
		NumberOfChairs = 20,
		HallId = 1,
		PriceFactor = 1.05m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	},
	new Bench
	{
		Id = 8,
		BenchClass = 3,
		NumberOfChairs = 20,
		HallId = 1,
		PriceFactor = 1.00m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	},
	new Bench
	{
		Id = 9,
		BenchClass = 3,
		NumberOfChairs = 20,
		HallId = 1,
		PriceFactor = 1.00m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	},
	new Bench
	{
		Id = 10,
		BenchClass = 3,
		NumberOfChairs = 20,
		HallId = 1,
		PriceFactor = 1.00m,
		CreatedBy = "admin",
		UpdateddBy = null,
		CreatedDate = new DateTime(2025, 9, 23),
		IsFull = false,
	}

);
	}
}
