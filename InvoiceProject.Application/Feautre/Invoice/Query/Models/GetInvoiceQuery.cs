using InvoiceProject.Application.Contracts.Invoice;

namespace InvoiceProject.Application.Feautre.Invoice.Query.Models;
public record GetInvoiceQuery(Guid id):IRequest<Result<InvoiceResponse>>;
