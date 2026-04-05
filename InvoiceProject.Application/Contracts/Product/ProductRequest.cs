namespace InvoiceProject.Application.Contracts.Product;

public record ProductRequest (string Name,string Code,decimal UnitPrice,int StockQuantity);
