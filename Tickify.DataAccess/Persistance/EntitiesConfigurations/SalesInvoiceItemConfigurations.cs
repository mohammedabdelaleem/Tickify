using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Tickify.Entities.Models;

namespace Tickify.DataAccess.Persistance.EntitiesConfigurations;

public class SalesInvoiceItemConfigurations : IEntityTypeConfiguration<SalesInvoiceItem>
{
	public void Configure(EntityTypeBuilder<SalesInvoiceItem> builder)
	{

		builder.HasKey(e => e.Id);

			builder.Property(e => e.InvoicePrice).HasColumnType("decimal(8, 2)");
			builder.Property(e => e.Qty).HasDefaultValue(1.0);

		builder.HasOne(d => d.Invoice).WithMany(p => p.SalesInvoiceItems)
				.HasForeignKey(d => d.InvoiceId)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_TbSalesInvoiceItems_TbSalesInvoices");

		builder.HasOne(d => d.Movie).WithMany(p => p.SalesInvoiceItems)
				.HasForeignKey(d => d.MovieId)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_TbSalesInvoiceItems_TbItems");
		
	}
}
