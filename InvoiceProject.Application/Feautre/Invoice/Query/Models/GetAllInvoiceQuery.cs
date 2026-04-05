using InvoiceProject.Application.Contracts.Invoice;

namespace InvoiceProject.Application.Feautre.Invoice.Query.Models;
public record GetAllInvoiceQuery():IRequest<Result<IEnumerable<InvoiceResponse>>>;