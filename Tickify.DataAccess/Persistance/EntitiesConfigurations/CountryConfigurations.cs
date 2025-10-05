

namespace Tickify.DataAccess.Persistance.EntitiesConfigurations;

public class CountryConfigurations : IEntityTypeConfiguration<Country>
{
	public void Configure(EntityTypeBuilder<Country> builder)
	{

		// Seed Countries
		string countriesJson = System.IO.File.ReadAllText("countries.json");
		List<Country> countries = System.Text.Json.JsonSerializer.Deserialize<List<Country>>(countriesJson)!;
		foreach (Country country in countries)
		{
			builder.HasData(country);
		}



	}
}
