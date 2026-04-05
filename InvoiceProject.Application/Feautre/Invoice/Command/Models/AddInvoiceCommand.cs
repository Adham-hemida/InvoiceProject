using InvoiceProject.Application.Contracts.Invoice;

namespace InvoiceProject.Application.Feautre.Invoice.Command.Models;
public record AddInvoiceCommand( InvoiceRequest InvoiceRequest) :IRequest<Result<InvoiceResponse>>; 
