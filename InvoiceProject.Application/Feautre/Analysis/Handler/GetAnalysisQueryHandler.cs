using InvoiceProject.Application.Contracts.Analysis;
using InvoiceProject.Application.Feautre.Analysis.Query;

namespace InvoiceProject.Application.Feautre.Analysis.Handler;
public class GetAnalysisQueryHandler( IAnalysisService analysisService) : IRequestHandler<GetAnalysisQuery, Result<AnalysisResponse>>
{
	private readonly IAnalysisService _analysisService = analysisService;

	public async Task<Result<AnalysisResponse>> Handle(GetAnalysisQuery request, CancellationToken cancellationToken)
	{
		return await _analysisService.ResultAsync(cancellationToken);
	}
}
