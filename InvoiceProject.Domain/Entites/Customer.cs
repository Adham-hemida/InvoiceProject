namespace InvoiceProject.Domain.Entites;
public class Customer
{
	public Guid Id { get; set; }=Guid.CreateVersion7();
	public string Name { get; set; } = string.Empty;
	public string Type { get; set; } = string.Empty;
	public string? Phone { get; set; }
	public string? City { get; set; }
	public string? Governate { get; set; }
	public string? Street { get; set; }
	public string? TaxNumber { get; set; }
	public string? NationalId { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	// Navigation
	public ICollection<Invoice> Invoices { get; set; } = [];
}