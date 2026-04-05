namespace InvoiceProject.Domain.Entites;
public class Product
{
	public Guid Id { get; set; } = Guid.CreateVersion7();
	public string Name { get; set; } = string.Empty;
	public string Code { get; set; } = string.Empty;
	public decimal UnitPrice { get; set; }
	public int StockQuantity { get; set; }
	public bool IsActive { get; set; } = true;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	// Navigation
	public ICollection<InvoiceItem> InvoiceItems { get; set; } = [];
}

