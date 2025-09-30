using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tickify.Entities.Models;

namespace Tickify.DataAccess.Persistance.EntitiesConfigurations;

public class SalesInvoiceItemConfigurations : IEntityTypeConfiguration<SalesInvoiceItem>
{
	public void Configure(EntityTypeBuilder<SalesInvoiceItem> builder)
	{
		builder.HasKey(e => e.Id);

		builder.Property(e => e.InvoicePrice)
			.HasColumnType("decimal(8, 2)");

		builder.Property(e => e.Qty)
			.HasDefaultValue(1.0);

		// Invoice (required) : cascade delete
		builder.HasOne(d => d.Invoice)
			.WithMany(p => p.SalesInvoiceItems)
			.HasForeignKey(d => d.InvoiceId)
			.OnDelete(DeleteBehavior.Cascade) // delete items when invoice is deleted
			.HasConstraintName("FK_TbSalesInvoiceItems_TbSalesInvoices");

		// Movie (optional) : set FK to NULL if movie deleted
		builder.HasOne(d => d.Movie)
			.WithMany(p => p.SalesInvoiceItems)
			.HasForeignKey(d => d.MovieId)
			.OnDelete(DeleteBehavior.SetNull) //  better than ClientSetNull for DB consistency
			.HasConstraintName("FK_TbSalesInvoiceItems_TbItems");
	}
}
