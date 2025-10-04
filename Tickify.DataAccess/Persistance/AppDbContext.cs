using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;

namespace Tickify.DataAccess.Persistance;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{

	public DbSet<Actor> Actors { get; set; }
	public DbSet<Movie> Movies { get; set; }
	public DbSet<Actor_Movie> Actors_Movies { get; set; }
	public DbSet<Producer> Producers { get; set; }
	public DbSet<Cinema> Cinemas { get; set; }
	public DbSet<Hall> Halls { get; set; }
	public DbSet<Bench> Benchs { get; set; }

	public DbSet<Country> Countries { get; set; }
	public DbSet<SalesInvoice> SalesInvoices { get; set; }
	public DbSet<SalesInvoiceItem> SalesInvoiceItems { get; set; }
	public DbSet<VwSalesInvoice> VwSalesInvoices { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

		// change on delete behaviour
		var cascadeFKs = modelBuilder.Model
			.GetEntityTypes().SelectMany(e => e.GetForeignKeys())
			.Where(fk => fk.DeleteBehavior == DeleteBehavior.Cascade && !fk.IsOwnership);

		foreach (var relationship in cascadeFKs)
		{
			relationship.DeleteBehavior = DeleteBehavior.Restrict;
		}
		/////////


		modelBuilder.Entity<VwSalesInvoice>(entity =>
		{
			entity
				.HasNoKey()
				.ToView("VwSalesInvoices");

			entity.Property(e => e.DelivryDate).HasColumnType("datetime");
			entity.Property(e => e.Email).HasMaxLength(256);
			entity.Property(e => e.InvoiceDate).HasColumnType("datetime");
			entity.Property(e => e.Name).HasMaxLength(400);
			entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");
			entity.Property(e => e.UserId).HasMaxLength(450);
			entity.Property(e => e.OrderStatus).HasMaxLength(50).IsRequired();
		});


		


		base.OnModelCreating(modelBuilder);
	}
}
