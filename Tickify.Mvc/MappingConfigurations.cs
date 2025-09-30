namespace Tickify.Mvc;


public class MappingConfigurations : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		
		
		config.NewConfig<SalesInvoice, SalesInvoice>()
			.Ignore(nameof(SalesInvoice.SalesInvoiceItems));

	}
}