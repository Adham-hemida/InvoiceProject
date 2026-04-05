namespace InvoiceProject.Domain.Entites;
public class Invoice
{
	public Guid Id { get; set; }=Guid.CreateVersion7();
	public string InvoiceNumber { get; set; } = string.Empty;

	public DateTime InvoiceDate { get; set; } = DateTime.Now;

	public decimal SubTotal { get; set; }
	public decimal TaxAmount { get; set; }
	public decimal DiscountAmount { get; set; }
	public decimal TotalAmount { get; set; }

	public string Status { get; set; } = "غير مدفوع";
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	// Navigation
	public Guid CustomerId { get; set; }
	public Customer Customer { get; set; } = default!;
	public ICollection<InvoiceItem> Items { get; set; } = [];
}
