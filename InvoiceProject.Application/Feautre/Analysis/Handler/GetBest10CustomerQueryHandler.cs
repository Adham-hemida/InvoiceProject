using InvoiceProject.Application.Feautre.Analysis.Query;

namespace InvoiceProject.Application.Feautre.Analysis.Handler;
public class GetBest10CustomerQueryHandler( IAnalysisService analysisService) : IRequestHandler<GetBest10CustomerQuery, Result<IEnumerable<CustomerResponse>>>
{
	private readonly IAnalysisService _analysisService = analysisService;

	public async Task<Result<IEnumerable<CustomerResponse>>> Handle(GetBest10CustomerQuery request, CancellationToken cancellationToken)
	{
		return await _analysisService.GetBest10CustomerAsync(cancellationToken);
	}
}
