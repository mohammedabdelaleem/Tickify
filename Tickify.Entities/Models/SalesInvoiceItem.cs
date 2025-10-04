using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Tickify.Entities.Models;

public  class SalesInvoiceItem
{
    public int Id { get; set; }

    public int? MovieId { get; set; } // if remove the movie let the history invoice 

    public int InvoiceId { get; set; }

    public int Qty { get; set; }

    public decimal InvoicePrice { get; set; }
	public int BenchClass { get; set; }   // 1, 2, 3 ...  
	public decimal PriceFactor { get; set; }

	public decimal FinalPrice { get; set; }

	public decimal Total {  get; set; }
    public string? Notes { get; set; }

    [ValidateNever] 
    public virtual SalesInvoice Invoice { get; set; } = null!;

	[ValidateNever]
	public virtual Movie? Movie { get; set; } = null!;
}
