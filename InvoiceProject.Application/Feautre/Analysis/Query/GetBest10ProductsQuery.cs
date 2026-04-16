using InvoiceProject.Application.Contracts.Product;

namespace InvoiceProject.Application.Feautre.Analysis.Query;
public record GetBest10ProductsQuery(): IRequest<Result<IEnumerable<ProductResponse>>>;
