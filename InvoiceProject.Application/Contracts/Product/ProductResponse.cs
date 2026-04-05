namespace InvoiceProject.Application.Contracts.Product;

public record ProductResponse(Guid Id,string Name, string Code, decimal UnitPrice, int StockQuantity);

