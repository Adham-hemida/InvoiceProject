using InvoiceProject.Application.Abstractions;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Command.Models;
public record DeleteProductCommand(Guid id):IRequest<Result>;
