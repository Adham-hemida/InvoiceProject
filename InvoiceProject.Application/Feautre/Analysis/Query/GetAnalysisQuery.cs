using InvoiceProject.Application.Contracts.Analysis;

namespace InvoiceProject.Application.Feautre.Analysis.Query;
public record GetAnalysisQuery(): IRequest<Result<AnalysisResponse>>;
