using Tickify.Entities.Models;

namespace Tickify.Mvc.Mapping;

public class MappingConfigurations : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		
		
		config.NewConfig<SalesInvoice, SalesInvoice>()
			.Ignore(nameof(SalesInvoice.SalesInvoiceItems))
			.Ignore(nameof(SalesInvoice.User))
			.Ignore(nameof(SalesInvoice.DelivryMan));


		config.NewConfig<SalesInvoiceItem, SalesInvoiceItem>()
			.Ignore(dest => dest.Id) // don’t overwrite PK
			.Ignore(dest => dest.InvoiceId);    // set manually in SaveAsync


	}
}