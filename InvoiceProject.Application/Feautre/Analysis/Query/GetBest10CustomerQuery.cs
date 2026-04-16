namespace InvoiceProject.Application.Feautre.Analysis.Query;
public record GetBest10CustomerQuery() : IRequest<Result<IEnumerable<CustomerResponse>>>;
