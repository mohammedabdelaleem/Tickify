namespace Tickify.DataAccess.Persistance.EntitiesConfigurations;

public class ApplicationUserConfigurations : IEntityTypeConfiguration<ApplicationUser>
{
	public void Configure(EntityTypeBuilder<ApplicationUser> builder)
	{
		builder.Property(x => x.FullName)
			.HasMaxLength(300);


		builder.HasData(new ApplicationUser
		{
			Id = DefaultUsers.AdminId,
			FullName = DefaultUsers.AdminName,
			Email = DefaultUsers.AdminEmail,
			NormalizedEmail = DefaultUsers.AdminEmail.ToUpper(),
			UserName = DefaultUsers.AdminEmail,
			NormalizedUserName = DefaultUsers.AdminEmail.ToUpper(),
			ConcurrencyStamp = DefaultUsers.AdminConcurrencyStamp,
			SecurityStamp = DefaultUsers.AdminSecurityStamp,
			EmailConfirmed = true, // don't forget this , We don't need default admin to sign in
			PasswordHash = DefaultUsers.AdminPasswordHash
		});

	}
}
