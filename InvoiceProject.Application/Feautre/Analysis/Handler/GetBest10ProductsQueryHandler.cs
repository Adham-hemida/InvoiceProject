using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Analysis.Query;

namespace InvoiceProject.Application.Feautre.Analysis.Handler;
public class GetBest10ProductsQueryHandler( IAnalysisService analysisService) : IRequestHandler<GetBest10ProductsQuery, Result<IEnumerable<ProductResponse>>>
{
	private readonly IAnalysisService _analysisService = analysisService;

	public async Task<Result<IEnumerable<ProductResponse>>> Handle(GetBest10ProductsQuery request, CancellationToken cancellationToken)
	{
		return await _analysisService.GetBest10ProductsAsync(cancellationToken);
	}
}
