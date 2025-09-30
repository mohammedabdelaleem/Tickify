using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Tickify.DataAccess.Persistance;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{

	public DbSet<Actor> Actors { get; set; }
	public DbSet<Movie> Movies { get; set; }
	public DbSet<Actor_Movie> Actors_Movies { get; set; }
	public DbSet<Producer> Producers { get; set; }
	public DbSet<Cinema> Cinemas { get; set; }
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
			entity.HasNoKey();
			entity.ToView("VwSalesInvoices");
		});
		base.OnModelCreating(modelBuilder);
	}
}
