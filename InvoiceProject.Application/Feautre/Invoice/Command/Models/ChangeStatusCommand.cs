using InvoiceProject.Application.Contracts.Invoice;

namespace InvoiceProject.Application.Feautre.Invoice.Command.Models;
public record ChangeStatusCommand(Guid Id,ChangeStatusRequest StatusRequest):IRequest<Result>;
