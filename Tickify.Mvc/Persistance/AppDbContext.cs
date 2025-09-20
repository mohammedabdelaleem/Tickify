using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Text.Json;

namespace Tickify.Mvc.Persistance;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{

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

		base.OnModelCreating(modelBuilder);
	}
}
