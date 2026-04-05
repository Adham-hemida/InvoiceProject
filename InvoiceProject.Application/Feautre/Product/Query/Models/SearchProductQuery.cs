using InvoiceProject.Application.Contracts.Product;

namespace InvoiceProject.Application.Feautre.Product.Query.Models;
public record SearchProductQuery(string Name):IRequest<Result<List<ProductResponse>>>;
