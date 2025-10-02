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
		},
		new ApplicationUser
		{
			Id = DefaultUsers.UserId,
			FullName = DefaultUsers.UserName,
			Email = DefaultUsers.UserEmail,
			NormalizedEmail = DefaultUsers.UserEmail.ToUpper(),
			UserName = DefaultUsers.UserEmail,
			NormalizedUserName = DefaultUsers.UserEmail.ToUpper(),
			ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp,
			SecurityStamp = DefaultUsers.UserSecurityStamp,
			EmailConfirmed = true, 
			PasswordHash = DefaultUsers.UserPasswordHash
		}

		,
		new ApplicationUser
		{
			Id = DefaultUsers.DeliveryManId,
			FullName = DefaultUsers.DeliveryManName,
			Email = DefaultUsers.DeliveryManEmail,
			NormalizedEmail = DefaultUsers.DeliveryManEmail.ToUpper(),
			UserName = DefaultUsers.DeliveryManEmail,
			NormalizedUserName = DefaultUsers.DeliveryManEmail.ToUpper(),
			ConcurrencyStamp = DefaultUsers.DeliveryManConcurrencyStamp,
			SecurityStamp = DefaultUsers.DeliveryManSecurityStamp,
			EmailConfirmed = true,
			PasswordHash = DefaultUsers.DeliveryManPasswordHash
		}
		);

	}
}
