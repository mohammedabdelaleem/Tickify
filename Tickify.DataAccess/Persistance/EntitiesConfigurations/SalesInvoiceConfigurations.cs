namespace Tickify.DataAccess.Persistance.EntitiesConfigurations;

public class SalesInvoiceConfigurations : IEntityTypeConfiguration<SalesInvoice>
{
	public void Configure(EntityTypeBuilder<SalesInvoice> builder)
	{

		
			builder.HasKey(e => e.Id);

		builder.Property(e => e.CreatedBy).HasDefaultValue("");
		builder.Property(e => e.DelivryDate).HasColumnType("datetime");
		builder.Property(e => e.InvoiceDate)
				.HasDefaultValueSql("(getdate())")
			.HasColumnType("datetime");
		

	
		  builder.HasMany(i => i.SalesInvoiceItems)
		 .WithOne(x => x.Invoice)
		  .HasForeignKey(x => x.InvoiceId)
		  .OnDelete(DeleteBehavior.Cascade);



	}
}
