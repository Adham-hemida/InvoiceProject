namespace InvoiceProject.Domain.Entites;
public class InvoiceItem
{
	public Guid Id { get; set; }=Guid.CreateVersion7();


	public int Quantity { get; set; }
	public decimal UnitPrice { get; set; }
	public decimal Discount { get; set; } = 0;
	public decimal TaxPercentage { get; set; } = 14;

	public decimal SalesTotal => Math.Round(UnitPrice * Quantity, 2);
	public decimal CalculatedDiscount => Math.Round(SalesTotal * Discount / 100, 2);
	public decimal NetTotal => Math.Round(SalesTotal - CalculatedDiscount, 2);
	public decimal TaxAmount => Math.Round(NetTotal * TaxPercentage / 100, 2);
	// Navigation

	public Guid InvoiceId { get; set; }
	public Invoice Invoice { get; set; } = default!;

	public Guid ProductId { get; set; }
	public Product Product { get; set; } = default!;
}
