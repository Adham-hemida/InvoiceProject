using InvoiceProject.Application.Contracts.Invoice;

namespace InvoiceProject.Application.Feautre.Invoice.Command.Models;
public record UpdateInvoiceCommand(Guid id,UpdateInvoiceRequest UpdateInvoiceRequest):IRequest<Result>;
