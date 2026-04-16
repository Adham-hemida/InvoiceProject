using InvoiceProject.Application.Contracts.Analysis;
using InvoiceProject.Application.Contracts.Product;

namespace InvoiceProject.Application.Interfaces.IServices;
public interface IAnalysisService
{
	Task<Result<AnalysisResponse>> ResultAsync(CancellationToken cancellationToken = default);
	Task<Result<IEnumerable<CustomerResponse>>> GetBest10CustomerAsync(CancellationToken cancellationToken);
	Task<Result<IEnumerable<ProductResponse>>> GetBest10ProductsAsync(CancellationToken cancellationToken);

}
