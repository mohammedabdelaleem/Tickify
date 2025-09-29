namespace Tickify.Entities.Models;

public  class SalesInvoiceItem
{
    public int Id { get; set; }

    public int MovieId { get; set; }

    public int InvoiceId { get; set; }

    public int Qty { get; set; }

    public decimal InvoicePrice { get; set; }
    public decimal Total {  get; set; }
    public string? Notes { get; set; }

    public virtual SalesInvoice Invoice { get; set; } = null!;

    public virtual Movie Movie { get; set; } = null!;
}
